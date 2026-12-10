import { useState } from "react";

import { useSession } from "@/auth/session";
import { Body, Button, ErrorText, Field, Screen, Title, useSubmit } from "@/components/ui";

export default function FamilySetup() {
  const { createFamily, joinFamily, signOut } = useSession();
  const [code, setCode] = useState("");
  const [name, setName] = useState("");
  const join = useSubmit(() => joinFamily(code));
  const create = useSubmit(() => createFamily(name));

  return (
    <Screen>
      <Title>Your family</Title>
      <Body muted>Food and recipes are shared with everyone in your family.</Body>

      <Field
        label="Invite code from a family member"
        value={code}
        onChangeText={setCode}
        autoCapitalize="characters"
        autoCorrect={false}
        onSubmitEditing={() => code.trim() && join.submit()}
      />
      <ErrorText>{join.error}</ErrorText>
      <Button title="Join family" onPress={join.submit} busy={join.busy} disabled={!code.trim()} />

      <Body muted>Or start a new one.</Body>
      <Field
        label="Family name"
        value={name}
        onChangeText={setName}
        maxLength={100}
        onSubmitEditing={() => name.trim() && create.submit()}
      />
      <ErrorText>{create.error}</ErrorText>
      <Button
        title="Create family"
        onPress={create.submit}
        busy={create.busy}
        disabled={!name.trim()}
      />

      <Button title="Sign out" variant="link" onPress={signOut} />
    </Screen>
  );
}
