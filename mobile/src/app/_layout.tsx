import { DarkTheme, DefaultTheme, Stack, ThemeProvider } from "expo-router";
import * as SplashScreen from "expo-splash-screen";
import { useEffect } from "react";
import { useColorScheme } from "react-native";

import { SessionProvider, useSession } from "@/auth/session";
import { useColors } from "@/components/theme";
import { Body, Button, Screen, Title } from "@/components/ui";
import { registerForReminders } from "@/notifications/reminders";

SplashScreen.preventAutoHideAsync();

export default function RootLayout() {
  const scheme = useColorScheme();
  const colors = useColors();
  const base = scheme === "dark" ? DarkTheme : DefaultTheme;
  const theme = {
    ...base,
    colors: {
      ...base.colors,
      primary: colors.accent,
      background: colors.background,
      card: colors.background,
      text: colors.text,
      border: colors.border,
    },
  };

  return (
    <ThemeProvider value={theme}>
      <SessionProvider>
        <RootNavigator />
      </SessionProvider>
    </ThemeProvider>
  );
}

function RootNavigator() {
  const { state, reload, signOut } = useSession();
  const loading = state.status === "loading";

  useEffect(() => {
    if (!loading) {
      SplashScreen.hide();
    }
  }, [loading]);

  const familyId = state.status === "signedIn" ? state.family?.id : undefined;

  useEffect(() => {
    if (familyId) {
      // Reminders are an extra: the app works without them, and the next start tries again.
      registerForReminders().catch((e) => console.warn("No expiry reminders:", e));
    }
  }, [familyId]);

  if (state.status === "loading") {
    return null;
  }

  if (state.status === "unreachable") {
    return (
      <Screen>
        <Title>No connection</Title>
        <Body muted>{state.message}</Body>
        <Button title="Try again" onPress={reload} />
        <Button title="Sign out" variant="link" onPress={signOut} />
      </Screen>
    );
  }

  const signedIn = state.status === "signedIn";
  const hasFamily = state.status === "signedIn" && state.family !== null;

  return (
    <Stack screenOptions={{ headerShown: false }}>
      <Stack.Protected guard={hasFamily}>
        <Stack.Screen name="index" options={{ title: "Kitchen" }} />
        <Stack.Screen name="add" options={{ title: "Add food", headerShown: true }} />
        <Stack.Screen
          name="item/[id]"
          options={{ title: "", headerShown: true, headerShadowVisible: false }}
        />
        <Stack.Screen name="edit/[id]" options={{ title: "Edit", headerShown: true }} />
        <Stack.Screen name="family" options={{ title: "Family", headerShown: true }} />
      </Stack.Protected>
      <Stack.Protected guard={signedIn && !hasFamily}>
        <Stack.Screen name="family-setup" options={{ title: "Your family" }} />
      </Stack.Protected>
      <Stack.Protected guard={!signedIn}>
        <Stack.Screen name="sign-in" options={{ title: "Sign in" }} />
        <Stack.Screen name="register" options={{ title: "Create account" }} />
      </Stack.Protected>
    </Stack>
  );
}
