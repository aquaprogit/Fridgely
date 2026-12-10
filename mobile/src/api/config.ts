import Constants from "expo-constants";
import { Platform } from "react-native";

const SERVER_PORT = 5127;

// In development the server runs on the same machine that serves the app:
// the browser's host on web, the Metro host on a phone.
function developmentUrl() {
  const host =
    Platform.OS === "web"
      ? window.location.hostname
      : Constants.expoConfig?.hostUri?.split(":")[0];
  return `http://${host ?? "localhost"}:${SERVER_PORT}`;
}

export const API_URL = process.env.EXPO_PUBLIC_API_URL ?? developmentUrl();
