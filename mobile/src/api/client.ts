import { API_URL } from "./config";
import * as storage from "./token-storage";

type Tokens = { accessToken: string; refreshToken: string };

type Options = { method?: "GET" | "POST" | "PUT" | "PATCH" | "DELETE"; body?: unknown };

export class ApiError extends Error {
  readonly status: number;

  /** `status` is 0 when the server could not be reached. */
  constructor(status: number, message: string) {
    super(message);
    this.status = status;
  }
}

let tokens: Tokens | null = null;
let refreshing: Promise<void> | null = null;
let onExpired = () => {};

export function setSessionExpiredHandler(handler: () => void) {
  onExpired = handler;
}

export function hasTokens() {
  return tokens !== null;
}

export async function loadTokens() {
  const [accessToken, refreshToken] = await Promise.all([
    storage.getItem("accessToken"),
    storage.getItem("refreshToken"),
  ]);
  tokens = accessToken && refreshToken ? { accessToken, refreshToken } : null;
}

async function saveTokens(next: Tokens | null) {
  tokens = next;
  // Stored separately: some iOS versions reject large values.
  await Promise.all([
    storage.setItem("accessToken", next?.accessToken ?? null),
    storage.setItem("refreshToken", next?.refreshToken ?? null),
  ]);
}

export async function login(email: string, password: string) {
  const response = await send("/auth/login", {
    method: "POST",
    body: { email, password },
  });
  if (response.status === 401) {
    const problem = await response.json().catch(() => null);
    throw new ApiError(
      401,
      problem?.detail === "LockedOut"
        ? "Too many wrong attempts. Try again in a few minutes."
        : "Wrong email or password.",
    );
  }
  await saveTokens(await read<Tokens>(response));
}

export function logout() {
  return saveTokens(null);
}

/** Calls the API as the signed-in user, renewing the access token if it has expired. */
export async function request<T>(path: string, options: Options = {}) {
  const used = tokens;
  let response = await send(path, options, used?.accessToken);

  if (response.status === 401 && used) {
    // Another request may have renewed the token while this one was in flight.
    if (tokens === used) {
      refreshing ??= refresh(used).finally(() => (refreshing = null));
      await refreshing;
    }
    if (tokens) {
      response = await send(path, options, tokens.accessToken);
    }
  }

  return read<T>(response);
}

async function refresh(expired: Tokens) {
  const response = await send("/auth/refresh", {
    method: "POST",
    body: { refreshToken: expired.refreshToken },
  });

  // The user signed out while we were waiting.
  if (tokens !== expired) {
    return;
  }

  if (response.status === 401) {
    await saveTokens(null);
    onExpired();
    return;
  }

  await saveTokens(await read<Tokens>(response));
}

async function send(path: string, { method = "GET", body }: Options, accessToken?: string) {
  const abort = new AbortController();
  const timeout = setTimeout(() => abort.abort(), 10_000);

  try {
    return await fetch(`${API_URL}${path}`, {
      method,
      headers: {
        ...(body !== undefined && { "Content-Type": "application/json" }),
        ...(accessToken && { Authorization: `Bearer ${accessToken}` }),
      },
      body: body === undefined ? undefined : JSON.stringify(body),
      signal: abort.signal,
    });
  } catch {
    throw new ApiError(0, `Can't reach the server at ${API_URL}.`);
  } finally {
    clearTimeout(timeout);
  }
}

async function read<T>(response: Response): Promise<T> {
  if (!response.ok) {
    throw new ApiError(response.status, await errorMessage(response));
  }

  const text = await response.text();
  return (text ? JSON.parse(text) : undefined) as T;
}

/** The server describes errors as problem details (RFC 9457). */
async function errorMessage(response: Response) {
  if (response.status === 429) {
    return "Too many attempts. Wait a minute and try again.";
  }

  const problem = await response.json().catch(() => null);
  if (problem?.errors) {
    const errors: Record<string, string[]> = { ...problem.errors };
    // Identity uses the email as the user name and would report both.
    if (errors.DuplicateUserName) {
      delete errors.DuplicateUserName;
      errors.DuplicateEmail = ["This email already has an account."];
    }
    return Object.values(errors).flat().join("\n");
  }

  return problem?.detail ?? `Something went wrong (${response.status}).`;
}
