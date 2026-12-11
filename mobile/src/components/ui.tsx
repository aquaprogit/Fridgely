import { useState, type ComponentRef, type ReactElement, type ReactNode, type Ref } from "react";
import {
  ActivityIndicator,
  KeyboardAvoidingView,
  Platform,
  Pressable,
  ScrollView,
  StyleSheet,
  Text,
  TextInput,
  View,
  type RefreshControlProps,
  type TextInputProps,
  type TextStyle,
} from "react-native";
import { SafeAreaView } from "react-native-safe-area-context";

import { useColors } from "./theme";

type ScreenProps = {
  children: ReactNode;
  refreshControl?: ReactElement<RefreshControlProps>;
  /** Starts at the top, under a header, instead of centring. */
  top?: boolean;
  /** Starts at the top of a screen without a header, below the status bar. */
  headerless?: boolean;
  /** Floats over the content, such as an add button or a snackbar. */
  overlay?: ReactNode;
};

/** Scrollable page that stays phone-width in a wide browser window. */
export function Screen({ children, refreshControl, top, headerless, overlay }: ScreenProps) {
  const colors = useColors();

  return (
    <SafeAreaView
      // A header already covers the top inset.
      edges={top && !headerless ? ["left", "right", "bottom"] : undefined}
      style={[styles.fill, { backgroundColor: colors.background }]}
    >
      <KeyboardAvoidingView
        style={styles.fill}
        behavior={Platform.OS === "ios" ? "padding" : undefined}
      >
        <ScrollView
          contentContainerStyle={[
            styles.content,
            (top || headerless) && styles.top,
            overlay ? styles.roomForOverlay : null,
          ]}
          keyboardShouldPersistTaps="handled"
          refreshControl={refreshControl}
        >
          <View style={styles.column}>{children}</View>
        </ScrollView>
        {overlay}
      </KeyboardAvoidingView>
    </SafeAreaView>
  );
}

export function Card({ children }: { children: ReactNode }) {
  const colors = useColors();
  return (
    <View
      style={[
        styles.card,
        { backgroundColor: colors.surface, borderColor: colors.border, boxShadow: cardShadow(colors.shadow) },
      ]}
    >
      {children}
    </View>
  );
}

/** A soft lift in light mode; dark mode separates surfaces by tone alone. */
export function cardShadow(color: string) {
  return `0 1px 3px ${color}`;
}

export function Title({ children }: { children: ReactNode }) {
  const colors = useColors();
  return (
    <Text accessibilityRole="header" style={[styles.title, { color: colors.text }]}>
      {children}
    </Text>
  );
}

export function Body({ children, muted }: { children: ReactNode; muted?: boolean }) {
  const colors = useColors();
  return (
    <Text style={[styles.body, { color: muted ? colors.muted : colors.text }]}>{children}</Text>
  );
}

export function ErrorText({ children }: { children: string | null }) {
  const colors = useColors();
  return children ? (
    <Text accessibilityRole="alert" style={[styles.body, { color: colors.danger }]}>
      {children}
    </Text>
  ) : null;
}

/**
 * For a field whose own background shows where typing goes: the browser preview's focus outline
 * would cut across it. React Native's types do not know "none", which only the web uses.
 */
export const noFocusOutline = { outlineStyle: "none" } as unknown as TextStyle;

export type InputRef = ComponentRef<typeof TextInput>;

type FieldProps = TextInputProps & { label: string; ref?: Ref<InputRef> };

export function Field({ label, ...input }: FieldProps) {
  const colors = useColors();

  return (
    <View style={styles.field}>
      <Text style={[styles.label, { color: colors.muted }]}>{label}</Text>
      <TextInput
        accessibilityLabel={label}
        placeholderTextColor={colors.muted}
        style={[
          styles.input,
          { color: colors.text, borderColor: colors.border, backgroundColor: colors.surface },
          input.style,
        ]}
        {...input}
      />
    </View>
  );
}

type ButtonProps = {
  title: string;
  onPress: () => void;
  busy?: boolean;
  disabled?: boolean;
  /** Primary for the screen's main action, tonal for frequent secondary ones, link for the rest. */
  variant?: "primary" | "tonal" | "link" | "danger";
  accessibilityLabel?: string;
};

export function Button({
  title,
  onPress,
  busy,
  disabled,
  variant = "primary",
  accessibilityLabel,
}: ButtonProps) {
  const colors = useColors();
  const inactive = busy || disabled;
  const { background, text } = {
    primary: { background: colors.accent, text: colors.onAccent },
    tonal: { background: colors.accentSoft, text: colors.accent },
    link: { background: "transparent", text: colors.accent },
    danger: { background: colors.dangerSoft, text: colors.danger },
  }[variant];

  return (
    <Pressable
      accessibilityRole="button"
      accessibilityLabel={accessibilityLabel}
      accessibilityState={{ disabled: inactive, busy }}
      disabled={inactive}
      onPress={onPress}
      style={({ pressed }) => [
        styles.button,
        { backgroundColor: background, opacity: disabled ? 0.45 : pressed ? 0.7 : 1 },
      ]}
    >
      {busy ? (
        <ActivityIndicator color={text} />
      ) : (
        <Text style={[styles.buttonText, { color: text }]}>{title}</Text>
      )}
    </Pressable>
  );
}

/** Runs a form action, tracking whether it is in progress and why it failed. */
export function useSubmit(action: () => Promise<void>) {
  const [busy, setBusy] = useState(false);
  const [error, setError] = useState<string | null>(null);

  async function submit() {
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

  return { submit, busy, error };
}

const styles = StyleSheet.create({
  fill: { flex: 1 },
  content: { flexGrow: 1, justifyContent: "center", padding: 24 },
  top: { justifyContent: "flex-start", padding: 16 },
  roomForOverlay: { paddingBottom: 96 },
  card: { borderWidth: StyleSheet.hairlineWidth, borderRadius: 16, padding: 16, gap: 8 },
  column: { width: "100%", maxWidth: 420, alignSelf: "center", gap: 16 },
  title: { fontSize: 32, fontWeight: "700", letterSpacing: -0.4 },
  body: { fontSize: 16, lineHeight: 22 },
  field: { gap: 6 },
  label: { fontSize: 14 },
  input: { borderWidth: 1, borderRadius: 12, paddingHorizontal: 14, minHeight: 48, fontSize: 16 },
  button: {
    minHeight: 48,
    borderRadius: 12,
    alignItems: "center",
    justifyContent: "center",
    paddingHorizontal: 16,
  },
  buttonText: { fontSize: 16, fontWeight: "600" },
});
