import { isRunningInExpoGo } from "expo";
import Constants from "expo-constants";
import { Platform } from "react-native";

import { request } from "@/api/client";

let registered: string | null = null;

/**
 * Asks to show notifications and tells the server where to send this phone's expiry reminders.
 * Does nothing where push cannot work: Expo Go on Android, or a project not linked to EAS.
 */
export async function registerForReminders() {
  const projectId: string | undefined =
    Constants.expoConfig?.extra?.eas?.projectId ?? Constants.easConfig?.projectId;
  if (!projectId || (Platform.OS === "android" && isRunningInExpoGo())) {
    return;
  }

  // Loaded only here: the library complains as soon as it is imported where push cannot work.
  const Notifications = await import("expo-notifications");

  // Without this, a reminder that arrives while the app is open is not shown.
  Notifications.setNotificationHandler({
    handleNotification: async () => ({
      shouldShowBanner: true,
      shouldShowList: true,
      shouldPlaySound: true,
      shouldSetBadge: false,
    }),
  });

  // Has to exist before Android 13 will ask for permission. The server sends to this name.
  if (Platform.OS === "android") {
    await Notifications.setNotificationChannelAsync("expiry", {
      name: "Expiry reminders",
      importance: Notifications.AndroidImportance.DEFAULT,
    });
  }

  let permission = await Notifications.getPermissionsAsync();
  if (!permission.granted && permission.canAskAgain) {
    permission = await Notifications.requestPermissionsAsync();
  }
  if (!permission.granted) {
    return;
  }

  const { data: token } = await Notifications.getExpoPushTokenAsync({ projectId });
  const { timeZone } = Intl.DateTimeFormat().resolvedOptions();
  await request("/devices", { method: "PUT", body: { token, timeZone } });
  registered = token;
}

/** Call while still signed in. */
export async function unregisterFromReminders() {
  if (registered) {
    await request(`/devices?token=${encodeURIComponent(registered)}`, { method: "DELETE" });
    registered = null;
  }
}
