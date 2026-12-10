import { DarkTheme, DefaultTheme, Stack, ThemeProvider } from "expo-router";
import * as SplashScreen from "expo-splash-screen";
import { useEffect } from "react";
import { useColorScheme } from "react-native";

import { SessionProvider, useSession } from "@/auth/session";
import { Body, Button, Screen, Title } from "@/components/ui";

SplashScreen.preventAutoHideAsync();

export default function RootLayout() {
  const scheme = useColorScheme();

  return (
    <ThemeProvider value={scheme === "dark" ? DarkTheme : DefaultTheme}>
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
        <Stack.Screen name="index" options={{ title: "Fridgely", headerShown: true }} />
        <Stack.Screen name="add" options={{ title: "Add food", headerShown: true }} />
        <Stack.Screen name="item/[id]" options={{ title: "Item", headerShown: true }} />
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
