import type { ReactNode } from "react";
import { Pressable, StyleSheet, Text } from "react-native";

import { useColors } from "./theme";

type ChipProps = {
  label: string;
  selected: boolean;
  onPress: () => void;
  /** Shown before the label, such as a coloured dot. */
  leading?: ReactNode;
  count?: number;
};

/** A filter: one of a row, selected or not. */
export function Chip({ label, selected, onPress, leading, count }: ChipProps) {
  const colors = useColors();

  return (
    <Pressable
      accessibilityRole="button"
      accessibilityState={{ selected }}
      accessibilityLabel={count === undefined ? label : `${label}, ${count}`}
      onPress={onPress}
      hitSlop={{ top: 8, bottom: 8 }}
      style={({ pressed }) => [
        styles.chip,
        {
          backgroundColor: selected ? colors.text : colors.control,
          opacity: pressed ? 0.7 : 1,
        },
      ]}
    >
      {leading}
      <Text style={[styles.label, { color: selected ? colors.background : colors.text }]}>
        {label}
        {count === undefined ? null : (
          <Text style={{ color: selected ? colors.background : colors.muted }}> {count}</Text>
        )}
      </Text>
    </Pressable>
  );
}

const styles = StyleSheet.create({
  chip: {
    height: 34,
    paddingHorizontal: 14,
    borderRadius: 17,
    flexDirection: "row",
    alignItems: "center",
    gap: 6,
  },
  label: { fontSize: 15, fontWeight: "500", fontVariant: ["tabular-nums"] },
});
