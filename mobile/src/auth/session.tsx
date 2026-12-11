import { createContext, use, useEffect, useState, type ReactNode } from "react";

import * as api from "@/api/client";
import { unregisterFromReminders } from "@/notifications/reminders";

export type Family = {
  id: string;
  name: string;
  inviteCode: string;
  members: { userId: string; email: string }[];
};

type State =
  | { status: "loading" }
  | { status: "signedOut" }
  | { status: "unreachable"; message: string }
  | { status: "signedIn"; family: Family | null };

async function fetchState(): Promise<State> {
  try {
    const family = await api.request<Family>("/families/current");
    return { status: "signedIn", family };
  } catch (error) {
    if (!api.hasTokens()) {
      return { status: "signedOut" };
    }
    if (error instanceof api.ApiError && error.status === 404) {
      return { status: "signedIn", family: null };
    }
    return { status: "unreachable", message: (error as Error).message };
  }
}

async function restoreState(): Promise<State> {
  await api.loadTokens();
  return api.hasTokens() ? fetchState() : { status: "signedOut" };
}

function useSessionState() {
  const [state, setState] = useState<State>({ status: "loading" });

  useEffect(() => {
    api.setSessionExpiredHandler(() => setState({ status: "signedOut" }));
    restoreState().then(setState);
  }, []);

  async function reload() {
    setState(await fetchState());
  }

  async function signIn(email: string, password: string) {
    await api.login(email.trim(), password);
    await reload();
  }

  async function register(email: string, password: string) {
    await api.request("/auth/register", {
      method: "POST",
      body: { email: email.trim(), password },
    });
    await signIn(email, password);
  }

  async function enterFamily(path: string, body: object) {
    try {
      const family = await api.request<Family>(path, { method: "POST", body });
      setState({ status: "signedIn", family });
    } catch (error) {
      // Already in a family, for example joined on another device.
      if (error instanceof api.ApiError && error.status === 409) {
        await reload();
      } else {
        throw error;
      }
    }
  }

  async function signOut() {
    // Signing out has to work without a connection too.
    await unregisterFromReminders().catch(() => {});
    await api.logout();
    setState({ status: "signedOut" });
  }

  return {
    state,
    reload,
    signIn,
    register,
    signOut,
    createFamily: (name: string) => enterFamily("/families", { name }),
    joinFamily: (inviteCode: string) => enterFamily("/families/join", { inviteCode }),
  };
}

const SessionContext = createContext<ReturnType<typeof useSessionState> | null>(null);

export function SessionProvider({ children }: { children: ReactNode }) {
  return <SessionContext value={useSessionState()}>{children}</SessionContext>;
}

export function useSession() {
  const session = use(SessionContext);
  if (!session) {
    throw new Error("useSession must be used inside SessionProvider");
  }
  return session;
}
