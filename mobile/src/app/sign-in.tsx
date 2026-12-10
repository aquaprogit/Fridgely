import { router } from "expo-router";
import { useRef, useState } from "react";

import { useSession } from "@/auth/session";
import { Body, Button, ErrorText, Field, Screen, Title, useSubmit, type InputRef } from "@/components/ui";

export default function SignIn() {
  const { signIn } = useSession();
  const [email, setEmail] = useState("");
  const [password, setPassword] = useState("");
  const passwordInput = useRef<InputRef>(null);
  const { submit, busy, error } = useSubmit(() => signIn(email, password));
  const incomplete = !email.trim() || !password;

  return (
    <Screen>
      <Title>Fridgely</Title>
      <Body muted>Sign in to see your family&apos;s food.</Body>
      <Field
        label="Email"
        value={email}
        onChangeText={setEmail}
        autoCapitalize="none"
        autoComplete="email"
        keyboardType="email-address"
        returnKeyType="next"
        onSubmitEditing={() => passwordInput.current?.focus()}
      />
      <Field
        ref={passwordInput}
        label="Password"
        value={password}
        onChangeText={setPassword}
        autoComplete="current-password"
        secureTextEntry
        onSubmitEditing={() => !incomplete && submit()}
      />
      <ErrorText>{error}</ErrorText>
      <Button title="Sign in" onPress={submit} busy={busy} disabled={incomplete} />
      <Button title="Create an account" variant="link" onPress={() => router.push("/register")} />
    </Screen>
  );
}
