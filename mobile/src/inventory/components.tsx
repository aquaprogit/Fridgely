import { Image } from "expo-image";
import { Pressable, StyleSheet, Text, useColorScheme, View } from "react-native";

import { Icon } from "@/components/icon";
import { DAY_DOTS, useColors } from "@/components/theme";
import { Body, Card, cardShadow } from "@/components/ui";

import { describeLeft, formatNumber, mainBrand, packageLabel } from "./amounts";
import type { Item, Product } from "./api";
import { addDays, daysUntil, describeExpiry, formatShortDate, weekday } from "./dates";
import { SOON_DAYS } from "./search";

export function productName(product: Product) {
  return product.englishCategory ? `${product.name} (${product.englishCategory})` : product.name;
}

/** The kitchen day sticker of the weekday a date falls on. */
export function DayDot({ date, size = 22 }: { date: string; size?: number }) {
  const scheme = useColorScheme();
  const colors = useColors();
  const dot = DAY_DOTS[weekday(date)];
  // Sunday's black sticker would vanish on a dark screen.
  const inverted = dot.name === "Sunday" && scheme === "dark";

  return (
    <View
      accessibilityElementsHidden
      importantForAccessibility="no"
      style={[
        styles.dot,
        {
          width: size,
          height: size,
          borderRadius: size / 2,
          backgroundColor: inverted ? "#E7EBE8" : dot.color,
          borderColor: colors.surface,
        },
      ]}
    >
      <Text
        style={[
          styles.dotText,
          { color: inverted ? "#1F2421" : dot.text, fontSize: Math.round(size * 0.4) },
        ]}
      >
        {dot.short}
      </Text>
    </View>
  );
}

export function ProductPhoto({ product, size = 56 }: { product: Product; size?: number }) {
  const colors = useColors();
  const style = {
    width: size,
    height: size,
    borderRadius: size * 0.2,
    backgroundColor: colors.control,
  };

  return product.imageUrl ? (
    <Image source={product.imageUrl} contentFit="cover" style={style} transition={150} />
  ) : (
    <View style={[style, styles.center]}>
      <Icon ios="fork.knife" android="restaurant" color={colors.muted} size={size * 0.4} />
    </View>
  );
}

/** Says something only when the date is close; later items show a plain date instead. */
export function ExpiryPill({ date }: { date: string }) {
  const colors = useColors();
  const days = daysUntil(date);

  if (days > SOON_DAYS) {
    return null;
  }

  const urgent = days <= 0;
  const label =
    days < 0 ? "Expired" : days === 0 ? "Today" : days === 1 ? "Tomorrow" : `In ${days} days`;

  return (
    <View
      style={[styles.pill, { backgroundColor: urgent ? colors.dangerSoft : colors.warningSoft }]}
    >
      <Text style={[styles.pillText, { color: urgent ? colors.danger : colors.warning }]}>
        {label}
      </Text>
    </View>
  );
}

export function ItemCard({ item, onPress }: { item: Item; onPress: () => void }) {
  const colors = useColors();
  const { product } = item;
  const soon = daysUntil(item.expiresOn) <= SOON_DAYS;

  return (
    <Pressable
      accessibilityRole="button"
      accessibilityLabel={`${productName(product)}, ${describeLeft(item.quantity, product)}, ${describeExpiry(item.expiresOn)}`}
      onPress={onPress}
      style={({ pressed }) => [
        styles.item,
        {
          backgroundColor: colors.surface,
          borderColor: colors.border,
          boxShadow: cardShadow(colors.shadow),
          opacity: pressed ? 0.75 : 1,
        },
      ]}
    >
      <View>
        <ProductPhoto product={product} />
        <View style={styles.sticker}>
          <DayDot date={item.expiresOn} />
        </View>
      </View>
      <View style={styles.fill}>
        <Text numberOfLines={2} style={[styles.name, { color: colors.text }]}>
          {productName(product)}
        </Text>
        <Text numberOfLines={1} style={[styles.detail, { color: colors.muted }]}>
          {describeLeft(item.quantity, product)}
        </Text>
      </View>
      {soon ? (
        <ExpiryPill date={item.expiresOn} />
      ) : (
        <Text style={[styles.date, { color: colors.muted }]}>
          {formatShortDate(item.expiresOn)}
        </Text>
      )}
    </Pressable>
  );
}

export function ItemCardSkeleton() {
  const colors = useColors();
  return (
    <View style={[styles.item, { backgroundColor: colors.surface, borderColor: colors.border }]}>
      <View style={[styles.block, { width: 56, height: 56, backgroundColor: colors.control }]} />
      <View style={[styles.fill, { gap: 8 }]}>
        <View
          style={[styles.block, { width: "70%", height: 14, backgroundColor: colors.control }]}
        />
        <View
          style={[styles.block, { width: "40%", height: 12, backgroundColor: colors.control }]}
        />
      </View>
    </View>
  );
}

type WeekStripProps = {
  items: Item[];
  selected: string | null;
  onSelect: (date: string | null) => void;
};

/** The next seven days as day stickers, with how much expires on each. Tapping one filters the list. */
export function WeekStrip({ items, selected, onSelect }: WeekStripProps) {
  const colors = useColors();
  const days = Array.from({ length: 7 }, (_, i) => addDays(i));

  return (
    <View style={styles.week}>
      {days.map((date, i) => {
        const count = items.filter((item) => item.expiresOn === date).length;
        const isSelected = selected === date;
        const when = i === 0 ? "today" : i === 1 ? "tomorrow" : formatShortDate(date);
        return (
          <Pressable
            key={date}
            accessibilityRole="button"
            accessibilityState={{ selected: isSelected }}
            accessibilityLabel={`${DAY_DOTS[weekday(date)].name}, ${when}, ${count === 1 ? "1 item" : `${count} items`}`}
            onPress={() => onSelect(isSelected ? null : date)}
            style={({ pressed }) => [
              styles.day,
              {
                borderColor: isSelected ? colors.text : "transparent",
                backgroundColor: i === 0 ? colors.control : "transparent",
                opacity: pressed ? 0.6 : 1,
              },
            ]}
          >
            <DayDot date={date} size={30} />
            <Text
              style={[
                styles.count,
                {
                  color: count === 0 ? colors.muted : colors.text,
                  fontWeight: count === 0 ? "400" : "700",
                },
              ]}
            >
              {count === 0 ? "–" : String(count)}
            </Text>
          </Pressable>
        );
      })}
    </View>
  );
}

export function ProductSummary({ product }: { product: Product }) {
  const colors = useColors();
  const details = [mainBrand(product), packageLabel(product)].filter(Boolean).join(" · ");

  return (
    <View style={styles.row}>
      <ProductPhoto product={product} />
      <View style={styles.fill}>
        <Text style={[styles.name, { color: colors.text }]}>{productName(product)}</Text>
        {details ? <Body muted>{details}</Body> : null}
      </View>
    </View>
  );
}

type QuantityProps = { value: number; onChange: (value: number) => void };

/** Whole packages up and down; an opened package keeps its fraction. */
export function Quantity({ value, onChange }: QuantityProps) {
  const colors = useColors();

  function step(label: string, ios: "minus" | "plus", android: "remove" | "add", next: number) {
    const disabled = next <= 0 || next > 999;
    return (
      <Pressable
        accessibilityRole="button"
        accessibilityLabel={label}
        disabled={disabled}
        onPress={() => onChange(next)}
        style={[styles.step, { backgroundColor: colors.control, opacity: disabled ? 0.4 : 1 }]}
      >
        <Icon ios={ios} android={android} color={colors.accent} />
      </Pressable>
    );
  }

  return (
    <Card>
      <View style={styles.row}>
        <View style={styles.fill}>
          <Body>Packages</Body>
        </View>
        {step("One fewer", "minus", "remove", value - 1)}
        <Text style={[styles.quantity, { color: colors.text }]}>{formatNumber(value)}</Text>
        {step("One more", "plus", "add", value + 1)}
      </View>
    </Card>
  );
}

const styles = StyleSheet.create({
  fill: { flex: 1, gap: 2 },
  row: { flexDirection: "row", alignItems: "center", gap: 12 },
  center: { alignItems: "center", justifyContent: "center" },
  dot: { alignItems: "center", justifyContent: "center", borderWidth: 2 },
  dotText: { fontWeight: "800", letterSpacing: -0.2 },
  pill: { paddingHorizontal: 10, paddingVertical: 4, borderRadius: 12 },
  pillText: { fontSize: 13, fontWeight: "700" },
  item: {
    flexDirection: "row",
    alignItems: "center",
    gap: 14,
    padding: 12,
    borderRadius: 16,
    borderWidth: StyleSheet.hairlineWidth,
  },
  sticker: { position: "absolute", right: -6, bottom: -6 },
  name: { fontSize: 16, fontWeight: "600", lineHeight: 21 },
  detail: { fontSize: 14, lineHeight: 19 },
  date: { fontSize: 14, fontVariant: ["tabular-nums"] },
  block: { borderRadius: 8 },
  week: { flexDirection: "row", justifyContent: "space-between" },
  day: {
    alignItems: "center",
    gap: 4,
    paddingVertical: 6,
    minWidth: 44,
    borderRadius: 14,
    borderWidth: 1.5,
  },
  count: { fontSize: 13, fontVariant: ["tabular-nums"] },
  step: { width: 44, height: 44, borderRadius: 12, alignItems: "center", justifyContent: "center" },
  quantity: {
    fontSize: 18,
    fontWeight: "600",
    minWidth: 36,
    textAlign: "center",
    fontVariant: ["tabular-nums"],
  },
});
