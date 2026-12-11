import { SymbolView } from "expo-symbols";
import type { ComponentProps } from "react";

type Names = Extract<ComponentProps<typeof SymbolView>["name"], object>;

type IconProps = {
  /** SF Symbol on iOS, Material Symbol on Android and in the browser. */
  ios: NonNullable<Names["ios"]>;
  android: NonNullable<Names["android"]>;
  color: string;
  size?: number;
};

/** Decorative: the control around it carries the accessible label. */
export function Icon({ ios, android, color, size = 22 }: IconProps) {
  return (
    <SymbolView
      name={{ ios, android, web: android }}
      tintColor={color}
      size={size}
      accessibilityElementsHidden
      importantForAccessibility="no"
    />
  );
}
