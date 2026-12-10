import { router, useFocusEffect } from "expo-router";
import { useCallback, useState } from "react";
import { Linking, Pressable, RefreshControl, StyleSheet, Text, View } from "react-native";

import { useColors } from "@/components/theme";
import { Body, Button, Card, ErrorText, Screen } from "@/components/ui";
import { listItems, type Item } from "@/inventory/api";
import { daysUntil, describeExpiry } from "@/inventory/dates";
import { ProductSummary } from "@/inventory/components";

export default function Inventory() {
  const colors = useColors();
  const [items, setItems] = useState<Item[] | null>(null);
  const [error, setError] = useState<string | null>(null);
  const [refreshing, setRefreshing] = useState(false);

  const load = useCallback(
    () =>
      listItems().then(
        (next) => {
          setItems(next);
          setError(null);
        },
        (e: Error) => setError(e.message),
      ),
    [],
  );

  // Reloads when coming back from adding or editing.
  useFocusEffect(
    useCallback(() => {
      load();
    }, [load]),
  );

  async function refresh() {
    setRefreshing(true);
    await load();
    setRefreshing(false);
  }

  function urgency(item: Item) {
    const days = daysUntil(item.expiresOn);
    return days < 0 ? colors.danger : days <= 3 ? colors.warning : colors.muted;
  }

  return (
    <Screen top refreshControl={<RefreshControl refreshing={refreshing} onRefresh={refresh} />}>
      <Button title="Add food" onPress={() => router.push("/add")} />
      <ErrorText>{error}</ErrorText>
      {error ? <Button title="Try again" variant="link" onPress={refresh} /> : null}
      {items?.length === 0 ? <Body muted>Nothing here yet. Add the first product.</Body> : null}

      {items?.map((item) => (
        <Pressable
          key={item.id}
          accessibilityRole="button"
          onPress={() => router.push({ pathname: "/item/[id]", params: { id: item.id } })}
        >
          <Card>
            <ProductSummary product={item.product} />
            <View style={styles.line}>
              <Text style={[styles.expiry, { color: urgency(item) }]}>
                {describeExpiry(item.expiresOn)}
              </Text>
              {item.quantity > 1 ? <Body muted>× {item.quantity}</Body> : null}
            </View>
          </Card>
        </Pressable>
      ))}

      <Button title="Family" variant="link" onPress={() => router.push("/family")} />
      <Pressable
        accessibilityRole="link"
        onPress={() => Linking.openURL("https://world.openfoodfacts.org")}
      >
        <Text style={[styles.credit, { color: colors.muted }]}>
          Product data from Open Food Facts
        </Text>
      </Pressable>
    </Screen>
  );
}

const styles = StyleSheet.create({
  line: { flexDirection: "row", justifyContent: "space-between", alignItems: "center" },
  expiry: { fontSize: 16, fontWeight: "600" },
  credit: { fontSize: 12, textAlign: "center" },
});
