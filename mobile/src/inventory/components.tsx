import { Image } from "expo-image";
import { Pressable, StyleSheet, Text, View } from "react-native";

import { useColors } from "@/components/theme";
import { Body, Card } from "@/components/ui";

import type { Product } from "./api";

export function ProductSummary({ product }: { product: Product }) {
  const colors = useColors();
  const details = [product.brand, product.packageSize].filter(Boolean).join(" · ");

  return (
    <View style={styles.row}>
      <Image
        source={product.imageUrl}
        contentFit="contain"
        style={[styles.image, { backgroundColor: colors.border }]}
      />
      <View style={styles.fill}>
        <Body>
          {product.name}
          {product.englishCategory ? ` (${product.englishCategory})` : ""}
        </Body>
        {details ? <Body muted>{details}</Body> : null}
      </View>
    </View>
  );
}

type QuantityProps = { value: number; onChange: (value: number) => void };

export function Quantity({ value, onChange }: QuantityProps) {
  const colors = useColors();

  function step(label: string, symbol: string, next: number) {
    const disabled = next < 1 || next > 999;
    return (
      <Pressable
        accessibilityRole="button"
        accessibilityLabel={label}
        disabled={disabled}
        onPress={() => onChange(next)}
        style={[styles.step, { borderColor: colors.border, opacity: disabled ? 0.4 : 1 }]}
      >
        <Text style={[styles.symbol, { color: colors.accent }]}>{symbol}</Text>
      </Pressable>
    );
  }

  return (
    <Card>
      <View style={styles.row}>
        <View style={styles.fill}>
          <Body>Quantity</Body>
        </View>
        {step("Fewer", "−", value - 1)}
        <Body>{String(value)}</Body>
        {step("More", "+", value + 1)}
      </View>
    </Card>
  );
}

const styles = StyleSheet.create({
  fill: { flex: 1 },
  row: { flexDirection: "row", alignItems: "center", gap: 12 },
  image: { width: 56, height: 56, borderRadius: 8 },
  step: {
    width: 44,
    height: 44,
    borderWidth: 1,
    borderRadius: 10,
    alignItems: "center",
    justifyContent: "center",
  },
  symbol: { fontSize: 24 },
});
