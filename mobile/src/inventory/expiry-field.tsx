import { DateTimePicker } from "@expo/ui/community/datetime-picker";
import { useState } from "react";
import { Platform, Pressable, StyleSheet, useColorScheme, View } from "react-native";

import { useColors } from "@/components/theme";
import { Body, Button, Card } from "@/components/ui";

import { formatDate, fromDate, toDate } from "./dates";

export type ExpiryProps = {
  value: string | null;
  onChange: (value: string) => void;
  /** Opens the calendar straight away, to save a tap while adding. */
  autoOpen?: boolean;
};

/** iOS shows the calendar on the page. Android opens it as a dialog. */
export function ExpiryField({ value, onChange, autoOpen }: ExpiryProps) {
  const colors = useColors();
  const scheme = useColorScheme() === "dark" ? "dark" : "light";
  const inline = Platform.OS === "ios";
  const [open, setOpen] = useState(autoOpen ?? false);

  const picker = (
    <DateTimePicker
      value={value ? toDate(value) : new Date()}
      mode="date"
      display={inline ? "inline" : "default"}
      accentColor={colors.accent}
      themeVariant={scheme}
      onValueChange={(_, date) => {
        setOpen(false);
        onChange(fromDate(date));
      }}
      onDismiss={() => setOpen(false)}
    />
  );
  const label = value ? formatDate(value) : "Choose a date";

  return (
    <View style={styles.gap}>
      <Pressable accessibilityRole="button" disabled={inline} onPress={() => setOpen(true)}>
        <Card>
          <Body muted>Expiry date</Body>
          <Body>{label}</Body>
        </Card>
      </Pressable>
      {inline || open ? picker : null}
      {/* The calendar starts on today, and tapping an already selected day reports nothing. */}
      {inline && !value ? (
        <Button title="Expires today" variant="link" onPress={() => onChange(fromDate(new Date()))} />
      ) : null}
    </View>
  );
}

const styles = StyleSheet.create({
  gap: { gap: 6 },
});
