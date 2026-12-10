import { useColors } from "@/components/theme";
import { Body, Card } from "@/components/ui";

import type { ExpiryProps } from "./expiry-field";

// The native picker has no web version, so the preview uses the browser's own.
export function ExpiryField({ value, onChange }: ExpiryProps) {
  const colors = useColors();

  return (
    <Card>
      <Body muted>Expiry date</Body>
      <input
        type="date"
        aria-label="Expiry date"
        value={value ?? ""}
        onChange={(event) => event.target.value && onChange(event.target.value)}
        style={{
          fontSize: 16,
          padding: 8,
          color: colors.text,
          background: "transparent",
          border: `1px solid ${colors.border}`,
          borderRadius: 8,
          colorScheme: "light dark",
        }}
      />
    </Card>
  );
}
