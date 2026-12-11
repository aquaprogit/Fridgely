import { router, useFocusEffect } from "expo-router";
import { useCallback, useMemo, useState } from "react";
import {
  Linking,
  Platform,
  Pressable,
  RefreshControl,
  ScrollView,
  StyleSheet,
  Text,
  TextInput,
  View,
} from "react-native";

import { Chip } from "@/components/chip";
import { Icon } from "@/components/icon";
import { useColors } from "@/components/theme";
import { Body, Button, Card, ErrorText, noFocusOutline, Screen, Title } from "@/components/ui";
import { listItems, type Item } from "@/inventory/api";
import { ItemCard, ItemCardSkeleton, WeekStrip } from "@/inventory/components";
import { matchesFilter, matchesSearch, type Filter } from "@/inventory/search";

const FILTERS: { kind: "all" | "soon" | "expired" | "opened"; label: string }[] = [
  { kind: "all", label: "All" },
  { kind: "soon", label: "Use soon" },
  { kind: "expired", label: "Expired" },
  { kind: "opened", label: "Opened" },
];

// iPhones put screen actions in the title bar; Android and the browser get a floating button.
const ADD_IN_TITLE = Platform.OS === "ios";

export default function Inventory() {
  const colors = useColors();
  const [items, setItems] = useState<Item[] | null>(null);
  const [error, setError] = useState<string | null>(null);
  const [refreshing, setRefreshing] = useState(false);
  const [query, setQuery] = useState("");
  const [filter, setFilter] = useState<Filter>({ kind: "all" });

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

  // Reloads when coming back from adding, using or editing.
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

  const found = useMemo(
    () => (items ?? []).filter((item) => matchesSearch(item, query)),
    [items, query],
  );
  const shown = found.filter((item) => matchesFilter(item, filter));

  function showEverything() {
    setQuery("");
    setFilter({ kind: "all" });
  }

  const addButton = (
    <Pressable
      accessibilityRole="button"
      accessibilityLabel="Add food"
      onPress={() => router.push("/add")}
      style={({ pressed }) => [
        styles.fab,
        { backgroundColor: colors.accent, opacity: pressed ? 0.85 : 1 },
      ]}
    >
      <Icon ios="barcode.viewfinder" android="barcode_scanner" color={colors.onAccent} />
      <Text style={[styles.fabText, { color: colors.onAccent }]}>Scan</Text>
    </Pressable>
  );

  return (
    <Screen
      headerless
      refreshControl={<RefreshControl refreshing={refreshing} onRefresh={refresh} />}
      overlay={ADD_IN_TITLE ? undefined : addButton}
    >
      <View style={styles.titleRow}>
        <Title>Kitchen</Title>
        <View style={styles.titleActions}>
          <IconButton
            label="Family"
            onPress={() => router.push("/family")}
            icon={<Icon ios="person.2" android="group" color={colors.accent} />}
          />
          {ADD_IN_TITLE ? (
            <IconButton
              label="Add food"
              onPress={() => router.push("/add")}
              icon={<Icon ios="plus" android="add" color={colors.accent} size={24} />}
            />
          ) : null}
        </View>
      </View>

      <View style={[styles.search, { backgroundColor: colors.control }]}>
        <Icon ios="magnifyingglass" android="search" color={colors.muted} size={20} />
        <TextInput
          accessibilityLabel="Search food"
          placeholder={items ? `Search ${items.length} items` : "Search"}
          placeholderTextColor={colors.muted}
          value={query}
          onChangeText={setQuery}
          returnKeyType="search"
          autoCorrect={false}
          clearButtonMode="never"
          style={[styles.searchInput, noFocusOutline, { color: colors.text }]}
        />
        {query ? (
          <Pressable
            accessibilityRole="button"
            accessibilityLabel="Clear search"
            onPress={() => setQuery("")}
            hitSlop={10}
          >
            <Icon ios="xmark.circle.fill" android="cancel" color={colors.muted} size={20} />
          </Pressable>
        ) : null}
      </View>

      <ScrollView
        horizontal
        showsHorizontalScrollIndicator={false}
        style={styles.chipScroll}
        contentContainerStyle={styles.chips}
      >
        {FILTERS.map(({ kind, label }) => (
          <Chip
            key={kind}
            label={label}
            selected={filter.kind === kind}
            count={
              kind === "all"
                ? undefined
                : found.filter((item) => matchesFilter(item, { kind })).length
            }
            onPress={() => setFilter({ kind })}
          />
        ))}
      </ScrollView>

      {items && items.length > 0 ? (
        <WeekStrip
          items={found}
          selected={filter.kind === "day" ? filter.date : null}
          onSelect={(date) => setFilter(date ? { kind: "day", date } : { kind: "all" })}
        />
      ) : null}

      <ErrorText>{error}</ErrorText>
      {error ? <Button title="Try again" variant="link" onPress={refresh} /> : null}

      {items === null && !error ? (
        <View style={styles.list}>
          <ItemCardSkeleton />
          <ItemCardSkeleton />
          <ItemCardSkeleton />
        </View>
      ) : null}

      {items?.length === 0 ? (
        <Card>
          <Text style={[styles.emptyTitle, { color: colors.text }]}>Nothing here yet</Text>
          <Body muted>
            Scan each product&apos;s barcode as you shop or unpack, and pick its expiry date.
            Fridgely reminds the family before anything goes off.
          </Body>
          <Button title="Scan the first product" onPress={() => router.push("/add")} />
        </Card>
      ) : null}

      {items && items.length > 0 && shown.length === 0 ? (
        <View style={styles.noMatch}>
          <Body muted>
            {query ? `No food matches “${query.trim()}” here.` : "Nothing in this group right now."}
          </Body>
          <Button title="Show everything" variant="link" onPress={showEverything} />
        </View>
      ) : null}

      <View style={styles.list}>
        {shown.map((item) => (
          <ItemCard
            key={item.id}
            item={item}
            onPress={() => router.push({ pathname: "/item/[id]", params: { id: item.id } })}
          />
        ))}
      </View>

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

function IconButton({
  label,
  onPress,
  icon,
}: {
  label: string;
  onPress: () => void;
  icon: React.ReactNode;
}) {
  return (
    <Pressable
      accessibilityRole="button"
      accessibilityLabel={label}
      onPress={onPress}
      style={({ pressed }) => [styles.iconButton, { opacity: pressed ? 0.5 : 1 }]}
    >
      {icon}
    </Pressable>
  );
}

const styles = StyleSheet.create({
  titleRow: {
    flexDirection: "row",
    alignItems: "center",
    justifyContent: "space-between",
    marginTop: 8,
  },
  titleActions: { flexDirection: "row", gap: 4 },
  iconButton: { width: 44, height: 44, alignItems: "center", justifyContent: "center" },
  search: {
    flexDirection: "row",
    alignItems: "center",
    gap: 8,
    height: 44,
    borderRadius: 12,
    paddingHorizontal: 12,
  },
  searchInput: { flex: 1, fontSize: 16, height: "100%" },
  chipScroll: { marginHorizontal: -16 },
  chips: { gap: 8, paddingHorizontal: 16 },
  list: { gap: 10 },
  noMatch: { alignItems: "flex-start", gap: 4 },
  emptyTitle: { fontSize: 20, fontWeight: "700" },
  credit: { fontSize: 12, textAlign: "center", marginTop: 8 },
  fab: {
    position: "absolute",
    right: 20,
    bottom: 24,
    height: 56,
    paddingHorizontal: 20,
    borderRadius: 16,
    flexDirection: "row",
    alignItems: "center",
    gap: 8,
    boxShadow: "0 4px 12px rgba(0, 0, 0, 0.2)",
  },
  fabText: { fontSize: 16, fontWeight: "700" },
});
