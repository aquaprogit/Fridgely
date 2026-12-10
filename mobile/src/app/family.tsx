import { useState } from "react";
import { RefreshControl, StyleSheet, Text } from "react-native";

import { useSession } from "@/auth/session";
import { useColors } from "@/components/theme";
import { Body, Button, Card, Screen, Title } from "@/components/ui";

export default function Family() {
  const { state, reload, signOut } = useSession();
  const colors = useColors();
  const [refreshing, setRefreshing] = useState(false);

  // The route guard only shows this screen to members of a family.
  if (state.status !== "signedIn" || !state.family) {
    return null;
  }
  const { family } = state;

  async function refresh() {
    setRefreshing(true);
    await reload();
    setRefreshing(false);
  }

  return (
    <Screen top refreshControl={<RefreshControl refreshing={refreshing} onRefresh={refresh} />}>
      <Title>{family.name}</Title>

      <Card>
        <Body muted>Invite code</Body>
        <Text selectable style={[styles.code, { color: colors.text }]}>
          {family.inviteCode}
        </Text>
        <Body muted>Others enter this code to join your family.</Body>
      </Card>

      <Card>
        <Body muted>Members</Body>
        {family.members.map((member) => (
          <Body key={member.userId}>{member.email}</Body>
        ))}
      </Card>

      <Button title="Sign out" variant="link" onPress={signOut} />
    </Screen>
  );
}

const styles = StyleSheet.create({
  code: { fontSize: 32, fontWeight: "700", letterSpacing: 4 },
});
