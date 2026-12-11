import { randomUUID } from "expo-crypto";
import { router, Stack, useFocusEffect, useLocalSearchParams } from "expo-router";
import { useCallback, useRef, useState } from "react";
import { Platform, Pressable, StyleSheet, Text, TextInput, View } from "react-native";

import { Chip } from "@/components/chip";
import { Snackbar } from "@/components/snackbar";
import { DAY_DOTS, useColors } from "@/components/theme";
import { Body, Button, Card, ErrorText, noFocusOutline, Screen } from "@/components/ui";
import {
  describeLeft,
  describeUse,
  formatNumber,
  mainBrand,
  packageLabel,
  roundAmount,
  splitPackages,
} from "@/inventory/amounts";
import { getItem, recordUse, throwAway, undoUse, type Item, type Product } from "@/inventory/api";
import {
  DayDot,
  ExpiryPill,
  ItemCardSkeleton,
  ProductPhoto,
  productName,
} from "@/inventory/components";
import { formatDate, weekday } from "@/inventory/dates";
import { NutritionCard } from "@/inventory/nutrition";

// The screen can be the first one open, for example after reloading the browser.
function leave() {
  if (router.canGoBack()) {
    router.back();
  } else {
    router.replace("/");
  }
}

export default function ItemScreen() {
  const { id } = useLocalSearchParams<{ id: string }>();
  const [item, setItem] = useState<Item | null>(null);
  const [error, setError] = useState<string | null>(null);

  // Reloads when coming back from editing.
  useFocusEffect(
    useCallback(() => {
      getItem(id).then(
        (next) => {
          setItem(next);
          setError(null);
        },
        (e: Error & { status?: number }) =>
          setError(e.status === 404 ? "This item is no longer in the inventory." : e.message),
      );
    }, [id]),
  );

  if (!item) {
    return <Screen top>{error ? <ErrorText>{error}</ErrorText> : <ItemCardSkeleton />}</Screen>;
  }

  return <Details item={item} onChange={setItem} />;
}

type LastUse = { id: string; message: string };

function Details({ item, onChange }: { item: Item; onChange: (item: Item) => void }) {
  const colors = useColors();
  const { product } = item;
  const [lastUse, setLastUse] = useState<LastUse | null>(null);
  const [busy, setBusy] = useState(false);
  const [error, setError] = useState<string | null>(null);
  const [custom, setCustom] = useState(false);
  const [confirmThrow, setConfirmThrow] = useState(false);
  // A use that failed keeps its ID, so trying again cannot subtract twice if it did arrive.
  const pending = useRef<{ amount: number; id: string } | null>(null);
  const finished = item.quantity === 0;

  async function run(action: () => Promise<void>) {
    if (busy) {
      return;
    }
    setBusy(true);
    setError(null);
    try {
      await action();
    } catch (e) {
      setError((e as Error).message);
    }
    setBusy(false);
  }

  function use(amount: number, message?: string) {
    const rounded = roundAmount(Math.min(amount, item.quantity));
    return run(async () => {
      if (pending.current?.amount !== rounded) {
        pending.current = { amount: rounded, id: randomUUID() };
      }
      const useId = pending.current.id;
      onChange(await recordUse(item.id, useId, rounded));
      pending.current = null;
      setCustom(false);
      setLastUse({ id: useId, message: message ?? describeUse(rounded, product) });
    });
  }

  function undo() {
    if (!lastUse) {
      return;
    }
    const { id } = lastUse;
    setLastUse(null);
    return run(async () => onChange(await undoUse(item.id, id)));
  }

  return (
    <Screen
      top
      overlay={
        lastUse ? (
          <Snackbar
            token={lastUse.id}
            message={lastUse.message}
            action={{ label: "Undo", onPress: undo }}
            onHide={() => setLastUse(null)}
          />
        ) : null
      }
    >
      <Stack.Screen
        options={{
          headerRight: finished
            ? undefined
            : () => (
                <Pressable
                  accessibilityRole="button"
                  onPress={() => router.push({ pathname: "/edit/[id]", params: { id: item.id } })}
                  hitSlop={12}
                >
                  <Text style={[styles.headerAction, { color: colors.accent }]}>Edit</Text>
                </Pressable>
              ),
        }}
      />

      <View style={styles.hero}>
        <ProductPhoto product={product} size={88} />
        <View style={styles.fill}>
          <Text accessibilityRole="header" style={[styles.name, { color: colors.text }]}>
            {productName(product)}
          </Text>
          {mainBrand(product) || packageLabel(product) ? (
            <Body muted>
              {[mainBrand(product), packageLabel(product)].filter(Boolean).join(" · ")}
            </Body>
          ) : null}
        </View>
      </View>

      <View style={styles.expiry}>
        <DayDot date={item.expiresOn} size={28} />
        <Text style={[styles.expiryText, { color: colors.text }]}>
          {DAY_DOTS[weekday(item.expiresOn)].name}, {formatDate(item.expiresOn)}
        </Text>
        <ExpiryPill date={item.expiresOn} />
      </View>

      {finished ? (
        <Card>
          <Text style={[styles.left, { color: colors.text }]}>All used up</Text>
          <Body muted>
            {lastUse ? "It is off the list. Undo below if that was a slip." : "It is off the list."}
          </Body>
          <Button title="Back to the list" variant="tonal" onPress={leave} />
        </Card>
      ) : (
        <Card>
          <View style={styles.leftRow}>
            <View style={styles.fill}>
              <Text style={[styles.left, { color: colors.text }]}>
                {splitPackages(item.quantity).part === 0
                  ? `${describeLeft(item.quantity, product)} left`
                  : describeLeft(item.quantity, product)}
              </Text>
            </View>
            <PackageMeter quantity={item.quantity} />
          </View>

          <Text style={[styles.question, { color: colors.muted }]}>How much did you use?</Text>
          <View style={styles.quick}>
            {[0.25, 0.5].map((amount) => (
              <QuickUse
                key={amount}
                label={amount === 0.25 ? "¼" : "½"}
                accessibilityLabel={amount === 0.25 ? "Use a quarter" : "Use half"}
                disabled={busy || amount > item.quantity + 0.0005}
                onPress={() => use(amount)}
              />
            ))}
            {item.quantity > 1 ? (
              <QuickUse
                label="1 pack"
                accessibilityLabel="Use one package"
                disabled={busy}
                onPress={() => use(1)}
              />
            ) : null}
            <QuickUse
              label="Other"
              accessibilityLabel="Use another amount"
              selected={custom}
              disabled={busy}
              onPress={() => setCustom(!custom)}
            />
          </View>

          {custom ? (
            <CustomAmount product={product} left={item.quantity} busy={busy} onUse={use} />
          ) : null}

          <View style={styles.finish}>
            <View style={styles.fill}>
              <Button
                title="Finished"
                variant="tonal"
                accessibilityLabel="Finished: all of it was eaten"
                disabled={busy}
                onPress={() => use(item.quantity, "Finished")}
              />
            </View>
            <View style={styles.fill}>
              <Button
                title="Thrown away"
                variant="danger"
                disabled={busy}
                onPress={() => setConfirmThrow(true)}
              />
            </View>
          </View>

          {confirmThrow ? (
            <View style={[styles.confirm, { borderColor: colors.danger }]}>
              <Text style={[styles.confirmText, { color: colors.text }]}>
                Throw away {describeLeft(item.quantity, product)}? This cannot be undone.
              </Text>
              <View style={styles.finish}>
                <View style={styles.fill}>
                  <Button title="Keep it" variant="link" onPress={() => setConfirmThrow(false)} />
                </View>
                <View style={styles.fill}>
                  <Button
                    title="Throw away"
                    variant="danger"
                    busy={busy}
                    onPress={() =>
                      run(async () => {
                        await throwAway(item.id);
                        leave();
                      })
                    }
                  />
                </View>
              </View>
            </View>
          ) : null}
          <ErrorText>{error}</ErrorText>
        </Card>
      )}

      <NutritionCard product={product} />
    </Screen>
  );
}

type QuickUseProps = {
  label: string;
  accessibilityLabel: string;
  onPress: () => void;
  disabled?: boolean;
  selected?: boolean;
};

function QuickUse({ label, accessibilityLabel, onPress, disabled, selected }: QuickUseProps) {
  const colors = useColors();
  return (
    <Pressable
      accessibilityRole="button"
      accessibilityLabel={accessibilityLabel}
      accessibilityState={{ disabled, selected }}
      disabled={disabled}
      onPress={onPress}
      style={({ pressed }) => [
        styles.quickButton,
        {
          backgroundColor: selected ? colors.text : colors.accentSoft,
          opacity: disabled ? 0.4 : pressed ? 0.7 : 1,
        },
      ]}
    >
      <Text style={[styles.quickText, { color: selected ? colors.background : colors.accent }]}>
        {label}
      </Text>
    </Pressable>
  );
}

/** Each package as a small jar, filled to what is left in it. */
function PackageMeter({ quantity }: { quantity: number }) {
  const colors = useColors();
  const { whole, part } = splitPackages(quantity);
  const fills = [...Array(Math.min(whole, 5)).fill(1), ...(part > 0 ? [part] : [])];
  const hidden = whole - Math.min(whole, 5);

  return (
    <View accessibilityElementsHidden importantForAccessibility="no" style={styles.meter}>
      {fills.map((fill, i) => (
        <View key={i} style={[styles.jar, { backgroundColor: colors.control }]}>
          <View style={{ height: `${fill * 100}%`, backgroundColor: colors.accent }} />
        </View>
      ))}
      {hidden > 0 ? <Text style={[styles.more, { color: colors.muted }]}>+{hidden}</Text> : null}
    </View>
  );
}

type CustomProps = {
  product: Product;
  left: number;
  busy: boolean;
  onUse: (packages: number) => void;
};

/** An amount in grams or millilitres when the package size is known, or a share of one package. */
function CustomAmount({ product, left, busy, onUse }: CustomProps) {
  const colors = useColors();
  const unit = product.packageAmount && product.packageUnit ? product.packageUnit : null;
  const [mode, setMode] = useState<"unit" | "percent">(unit ? "unit" : "percent");
  const [text, setText] = useState("");
  const value = Number(text.replace(",", "."));
  const valid = text.trim() !== "" && Number.isFinite(value) && value > 0;
  const packages = !valid ? 0 : mode === "unit" ? value / product.packageAmount! : value / 100;
  const suffix = mode === "unit" ? unit! : "% of a package";
  const leftInUnit = unit ? `${formatNumber(left * product.packageAmount!)} ${unit}` : null;
  const all = valid && packages >= left - 0.0005;

  return (
    <View style={styles.custom}>
      {unit ? (
        <View style={styles.modes}>
          <Chip label={unit} selected={mode === "unit"} onPress={() => setMode("unit")} />
          <Chip
            label="% of a package"
            selected={mode === "percent"}
            onPress={() => setMode("percent")}
          />
        </View>
      ) : null}
      <View style={[styles.amountField, { backgroundColor: colors.control }]}>
        <TextInput
          accessibilityLabel={`Amount in ${suffix}`}
          value={text}
          onChangeText={setText}
          keyboardType="decimal-pad"
          placeholder="0"
          placeholderTextColor={colors.muted}
          autoFocus
          style={[styles.amountInput, noFocusOutline, { color: colors.text }]}
        />
        <Text style={[styles.amountUnit, { color: colors.muted }]}>{suffix}</Text>
      </View>
      {mode === "unit" && leftInUnit ? <Body muted>{leftInUnit} left</Body> : null}
      <Button
        title={
          all
            ? `Use all that is left${leftInUnit ? ` (${leftInUnit})` : ""}`
            : valid
              ? `Use ${formatNumber(value)} ${mode === "unit" ? unit : "%"}`
              : "Use"
        }
        disabled={!valid || packages < 0.001}
        busy={busy}
        onPress={() => onUse(packages)}
      />
    </View>
  );
}

const styles = StyleSheet.create({
  fill: { flex: 1 },
  // The browser header puts no space after its right-hand button.
  headerAction: { fontSize: 17, fontWeight: "600", marginRight: Platform.OS === "web" ? 16 : 0 },
  hero: { flexDirection: "row", gap: 16, alignItems: "center" },
  name: { fontSize: 22, fontWeight: "700", lineHeight: 28 },
  expiry: { flexDirection: "row", alignItems: "center", gap: 10, flexWrap: "wrap" },
  expiryText: { fontSize: 16, fontWeight: "500" },
  question: { fontSize: 15 },
  leftRow: { flexDirection: "row", alignItems: "flex-end", gap: 12, marginBottom: 8 },
  left: { fontSize: 24, fontWeight: "700", lineHeight: 30 },
  meter: { flexDirection: "row", alignItems: "flex-end", gap: 4 },
  jar: {
    width: 16,
    height: 30,
    borderRadius: 4,
    overflow: "hidden",
    justifyContent: "flex-end",
  },
  more: { fontSize: 13, fontWeight: "600", marginLeft: 2 },
  quick: { flexDirection: "row", gap: 8 },
  quickButton: {
    flex: 1,
    minHeight: 52,
    borderRadius: 12,
    alignItems: "center",
    justifyContent: "center",
  },
  quickText: { fontSize: 18, fontWeight: "700" },
  custom: { gap: 10, marginTop: 4 },
  modes: { flexDirection: "row", gap: 8 },
  amountField: {
    flexDirection: "row",
    alignItems: "center",
    borderRadius: 12,
    paddingHorizontal: 14,
    height: 52,
    gap: 8,
  },
  // The field's own background shows focus; the browser's outline would cut across it.
  amountInput: { flex: 1, fontSize: 20, fontWeight: "600", height: "100%" },
  amountUnit: { fontSize: 16 },
  finish: { flexDirection: "row", gap: 10, marginTop: 8 },
  confirm: { borderRadius: 12, borderWidth: 1, padding: 12, gap: 4 },
  confirmText: { fontSize: 15, lineHeight: 21 },
});
