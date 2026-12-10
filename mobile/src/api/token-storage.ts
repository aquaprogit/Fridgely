import * as SecureStore from "expo-secure-store";

export function getItem(key: string) {
  return SecureStore.getItemAsync(key);
}

export async function setItem(key: string, value: string | null) {
  if (value === null) {
    await SecureStore.deleteItemAsync(key);
  } else {
    await SecureStore.setItemAsync(key, value);
  }
}
