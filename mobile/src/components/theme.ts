import { useColorScheme } from "react-native";

const light = {
  background: "#F7F8FA",
  surface: "#FFFFFF",
  text: "#14171F",
  muted: "#5B6270",
  border: "#D5D9E0",
  accent: "#1668C7",
  onAccent: "#FFFFFF",
  danger: "#B3261E",
  warning: "#8A5300",
};

const dark: typeof light = {
  background: "#101216",
  surface: "#1A1D23",
  text: "#F2F3F5",
  muted: "#A5ACB8",
  border: "#343944",
  accent: "#6CB0FF",
  onAccent: "#0B1A2C",
  danger: "#FF8A80",
  warning: "#FFC266",
};

export function useColors() {
  return useColorScheme() === "dark" ? dark : light;
}
