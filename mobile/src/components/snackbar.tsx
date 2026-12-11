import { useEffect, useEffectEvent, useState } from "react";
import { AccessibilityInfo, Animated, Pressable, StyleSheet, Text, View } from "react-native";

import { useColors } from "./theme";

type SnackbarProps = {
  message: string;
  action?: { label: string; onPress: () => void };
  onHide: () => void;
  /** Changes to show the message afresh, for example the ID of the latest action. */
  token: string;
};

const VISIBLE_MS = 6000;

/** A short confirmation along the bottom, with one action such as Undo. */
export function Snackbar({ message, action, onHide, token }: SnackbarProps) {
  const colors = useColors();
  const [enter] = useState(() => new Animated.Value(0));
  const hide = useEffectEvent(onHide);
  const announce = useEffectEvent(() => AccessibilityInfo.announceForAccessibility(message));

  useEffect(() => {
    let cancelled = false;
    announce();
    AccessibilityInfo.isReduceMotionEnabled().then((reduce) => {
      if (cancelled) {
        return;
      }
      enter.setValue(reduce ? 1 : 0);
      Animated.timing(enter, { toValue: 1, duration: 200, useNativeDriver: true }).start();
    });
    const timer = setTimeout(() => hide(), VISIBLE_MS);
    return () => {
      cancelled = true;
      clearTimeout(timer);
    };
  }, [token, enter]);

  return (
    <View pointerEvents="box-none" style={styles.dock}>
      <Animated.View
        accessibilityLiveRegion="polite"
        style={[
          styles.bar,
          {
            backgroundColor: colors.text,
            opacity: enter,
            transform: [
              { translateY: enter.interpolate({ inputRange: [0, 1], outputRange: [16, 0] }) },
            ],
          },
        ]}
      >
        <Text style={[styles.message, { color: colors.background }]}>{message}</Text>
        {action ? (
          <Pressable
            accessibilityRole="button"
            onPress={action.onPress}
            hitSlop={8}
            style={({ pressed }) => [styles.action, { opacity: pressed ? 0.6 : 1 }]}
          >
            <Text style={[styles.actionText, { color: colors.accentSoft }]}>{action.label}</Text>
          </Pressable>
        ) : null}
      </Animated.View>
    </View>
  );
}

const styles = StyleSheet.create({
  dock: {
    position: "absolute",
    left: 0,
    right: 0,
    bottom: 16,
    alignItems: "center",
    paddingHorizontal: 16,
  },
  bar: {
    width: "100%",
    maxWidth: 420,
    minHeight: 52,
    borderRadius: 14,
    paddingLeft: 16,
    paddingRight: 6,
    flexDirection: "row",
    alignItems: "center",
    gap: 8,
  },
  message: { flex: 1, fontSize: 15, paddingVertical: 14 },
  action: { minHeight: 44, paddingHorizontal: 12, justifyContent: "center" },
  actionText: { fontSize: 15, fontWeight: "700" },
});
