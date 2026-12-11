import { useColorScheme } from "react-native";

const light = {
  background: "#F3F6F4",
  surface: "#FFFFFF",
  /** Fields, chips and other controls sitting on the background. */
  control: "#E7EDE9",
  text: "#17201A",
  muted: "#5B665F",
  border: "#D8E0DA",
  accent: "#1F7A45",
  accentSoft: "#DCEFE3",
  onAccent: "#FFFFFF",
  danger: "#B3261E",
  dangerSoft: "#FBE3E0",
  warning: "#8A5300",
  warningSoft: "#FFEFC7",
  shadow: "rgba(23, 32, 26, 0.08)",
};

const dark: typeof light = {
  background: "#0E1310",
  surface: "#192019",
  control: "#242C26",
  text: "#EDF2EE",
  muted: "#A2ADA5",
  border: "#2F3831",
  accent: "#6CD196",
  accentSoft: "#1D3626",
  onAccent: "#0A2214",
  danger: "#FF8A80",
  dangerSoft: "#3C1E1B",
  warning: "#FFC266",
  warningSoft: "#3A2D10",
  shadow: "transparent",
};

export type Colors = typeof light;

export function useColors() {
  return useColorScheme() === "dark" ? dark : light;
}

/**
 * The day-dot stickers restaurant kitchens put on containers, by the weekday the food expires.
 * Index 0 is Sunday, as `Date.getDay()` counts.
 */
export const DAY_DOTS = [
  { name: "Sunday", short: "Su", color: "#1F2421", text: "#FFFFFF" },
  { name: "Monday", short: "Mo", color: "#2B6CB0", text: "#FFFFFF" },
  { name: "Tuesday", short: "Tu", color: "#F4C20D", text: "#1F2421" },
  { name: "Wednesday", short: "We", color: "#D93A2B", text: "#FFFFFF" },
  { name: "Thursday", short: "Th", color: "#7A4A2A", text: "#FFFFFF" },
  { name: "Friday", short: "Fr", color: "#2F9E44", text: "#FFFFFF" },
  { name: "Saturday", short: "Sa", color: "#F08C00", text: "#1F2421" },
] as const;
