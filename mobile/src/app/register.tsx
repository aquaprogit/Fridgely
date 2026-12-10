import { router } from "expo-router";
import { useRef, useState } from "react";

import { useSession } from "@/auth/session";
import { Button, ErrorText, Field, Screen, Title, useSubmit, type InputRef } from "@/components/ui";

export default function Register() {
  const { register } = useSession();
  const [email, setEmail] = useState("");
  const [password, setPassword] = useState("");
  const passwordInput = useRef<InputRef>(null);
  const { submit, busy, error } = useSubmit(() => register(email, password));
  const incomplete = !email.trim() || password.length < 8;

  return (
    <Screen>
      <Title>Create account</Title>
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
        label="Password (8 characters or more)"
        value={password}
        onChangeText={setPassword}
        autoComplete="new-password"
        secureTextEntry
        onSubmitEditing={() => !incomplete && submit()}
      />
      <ErrorText>{error}</ErrorText>
      <Button title="Create account" onPress={submit} busy={busy} disabled={incomplete} />
      <Button
        title="I already have an account"
        variant="link"
        onPress={() => router.replace("/sign-in")}
      />
    </Screen>
  );
}
