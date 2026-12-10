// SecureStore has no web version. The browser build is only a preview for development.
export async function getItem(key: string) {
  return localStorage.getItem(key);
}

export async function setItem(key: string, value: string | null) {
  if (value === null) {
    localStorage.removeItem(key);
  } else {
    localStorage.setItem(key, value);
  }
}
