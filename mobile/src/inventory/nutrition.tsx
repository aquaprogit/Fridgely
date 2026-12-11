import { Linking, Pressable, StyleSheet, Text, View } from "react-native";

import { useColors } from "@/components/theme";
import { Card } from "@/components/ui";

import { formatNumber } from "./amounts";
import type { Nutrition, Product } from "./api";

// Nutri-Score's own colours, A to E.
const GRADES = [
  { letter: "A", color: "#038141", text: "#FFFFFF" },
  { letter: "B", color: "#85BB2F", text: "#FFFFFF" },
  { letter: "C", color: "#FECB02", text: "#1F2421" },
  { letter: "D", color: "#EE8100", text: "#FFFFFF" },
  { letter: "E", color: "#E63E11", text: "#FFFFFF" },
];

export function NutriScore({ grade }: { grade: string }) {
  const colors = useColors();
  const active = grade.toUpperCase();

  return (
    <View
      accessible
      accessibilityLabel={`Nutri-Score ${active}`}
      style={[styles.score, { borderTopColor: colors.border }]}
    >
      <Text style={[styles.scoreLabel, { color: colors.muted }]}>Nutri-Score</Text>
      <View style={styles.grades}>
        {GRADES.map((g) => {
          const on = g.letter === active;
          return (
            <View
              key={g.letter}
              style={[
                styles.grade,
                on ? styles.gradeOn : null,
                { backgroundColor: g.color, opacity: on ? 1 : 0.4 },
              ]}
            >
              <Text style={[styles.gradeText, { color: g.text, fontSize: on ? 18 : 13 }]}>
                {g.letter}
              </Text>
            </View>
          );
        })}
      </View>
    </View>
  );
}

const KEY: { key: keyof Nutrition; label: string }[] = [
  { key: "proteins", label: "Protein" },
  { key: "fat", label: "Fat" },
  { key: "carbohydrates", label: "Carbs" },
];

const MORE: { key: keyof Nutrition; label: string; indent?: boolean }[] = [
  { key: "saturatedFat", label: "of which saturated", indent: true },
  { key: "sugars", label: "Sugars" },
  { key: "fiber", label: "Fibre" },
  { key: "salt", label: "Salt" },
  { key: "water", label: "Water" },
];

/** Only what Open Food Facts knows: a missing value is unknown, not zero. */
export function NutritionCard({ product }: { product: Product }) {
  const colors = useColors();
  const { nutrition, nutriScore } = product;
  const per = product.packageUnit === "ml" ? "100 ml" : "100 g";
  const more = nutrition ? MORE.filter(({ key }) => nutrition[key] !== null) : [];

  return (
    <Card>
      <View style={styles.heading}>
        <Text accessibilityRole="header" style={[styles.title, { color: colors.text }]}>
          Nutrition
        </Text>
        {nutrition ? <Text style={[styles.per, { color: colors.muted }]}>per {per}</Text> : null}
      </View>

      {nutrition ? (
        <>
          <View style={styles.key}>
            {nutrition.energyKcal !== null ? (
              <Figure value={formatNumber(nutrition.energyKcal)} unit="kcal" label="Energy" />
            ) : null}
            {KEY.map(({ key, label }) =>
              nutrition[key] !== null ? (
                <Figure key={key} value={formatNumber(nutrition[key])} unit="g" label={label} />
              ) : null,
            )}
          </View>
          {more.map(({ key, label, indent }) => (
            <View key={key} style={[styles.line, { borderTopColor: colors.border }]}>
              <Text
                style={[
                  styles.lineLabel,
                  { color: indent ? colors.muted : colors.text },
                  indent && styles.indent,
                ]}
              >
                {label}
              </Text>
              <Text style={[styles.lineValue, { color: colors.text }]}>
                {formatNumber(nutrition[key]!)} g
              </Text>
            </View>
          ))}
        </>
      ) : (
        <Text style={[styles.per, { color: colors.muted }]}>
          Open Food Facts has no nutrition values for this product.
        </Text>
      )}

      {nutriScore ? <NutriScore grade={nutriScore} /> : null}

      <Pressable
        accessibilityRole="link"
        onPress={() =>
          Linking.openURL(`https://world.openfoodfacts.org/product/${product.barcode}`)
        }
        hitSlop={8}
      >
        <Text style={[styles.credit, { color: colors.muted }]}>
          Data from Open Food Facts (ODbL) ·{" "}
          <Text style={{ color: colors.accent }}>View or correct</Text>
        </Text>
      </Pressable>
    </Card>
  );
}

function Figure({ value, unit, label }: { value: string; unit: string; label: string }) {
  const colors = useColors();
  return (
    <View accessible accessibilityLabel={`${label} ${value} ${unit}`} style={styles.figure}>
      <Text style={[styles.figureValue, { color: colors.text }]}>
        {value}
        <Text style={[styles.figureUnit, { color: colors.muted }]}> {unit}</Text>
      </Text>
      <Text style={[styles.figureLabel, { color: colors.muted }]}>{label}</Text>
    </View>
  );
}

const styles = StyleSheet.create({
  heading: { flexDirection: "row", alignItems: "baseline", justifyContent: "space-between" },
  title: { fontSize: 20, fontWeight: "700" },
  per: { fontSize: 14, lineHeight: 20 },
  key: { flexDirection: "row", flexWrap: "wrap", rowGap: 12, marginVertical: 4 },
  figure: { width: "25%", minWidth: 72, gap: 2 },
  figureValue: { fontSize: 20, fontWeight: "700", fontVariant: ["tabular-nums"] },
  figureUnit: { fontSize: 13, fontWeight: "500" },
  figureLabel: { fontSize: 13 },
  line: {
    flexDirection: "row",
    justifyContent: "space-between",
    paddingVertical: 9,
    borderTopWidth: StyleSheet.hairlineWidth,
  },
  lineLabel: { fontSize: 15 },
  indent: { paddingLeft: 12 },
  lineValue: { fontSize: 15, fontVariant: ["tabular-nums"] },
  score: {
    flexDirection: "row",
    alignItems: "center",
    justifyContent: "space-between",
    paddingVertical: 10,
    borderTopWidth: StyleSheet.hairlineWidth,
  },
  scoreLabel: { fontSize: 14, fontWeight: "600" },
  grades: { flexDirection: "row", alignItems: "center", gap: 3 },
  grade: { width: 24, height: 28, borderRadius: 6, alignItems: "center", justifyContent: "center" },
  gradeOn: { width: 32, height: 36, borderRadius: 8 },
  gradeText: { fontWeight: "800" },
  credit: { fontSize: 13, lineHeight: 18, marginTop: 4 },
});
