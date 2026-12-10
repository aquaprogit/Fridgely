import { CameraView, useCameraPermissions, type BarcodeType } from "expo-camera";
import { randomUUID } from "expo-crypto";
import { router } from "expo-router";
import { useRef, useState } from "react";
import { Platform, StyleSheet, View } from "react-native";

import { Body, Button, Card, ErrorText, Field, Screen, useSubmit } from "@/components/ui";
import { addItem, findProduct, type Product } from "@/inventory/api";
import { ProductSummary, Quantity } from "@/inventory/components";
import { ExpiryField } from "@/inventory/expiry-field";

const BARCODE_TYPES: BarcodeType[] = ["ean13", "ean8", "upc_a", "upc_e"];

// After saving, the same package is often still in front of the camera.
const RESCAN_DELAY_MS = 4000;

type Scanned = { id: string; product: Product };

/** Scan, pick the date, save, scan the next one. */
export default function Add() {
  const [scanned, setScanned] = useState<Scanned | null>(null);
  const [lastAdded, setLastAdded] = useState<{ name: string; barcode: string; at: number } | null>(
    null,
  );
  const [typed, setTyped] = useState("");
  const [looking, setLooking] = useState(false);
  const [error, setError] = useState<string | null>(null);
  const [torch, setTorch] = useState(false);
  // The camera reports the same code many times a second.
  const busy = useRef(false);
  const rejected = useRef<{ barcode: string; at: number } | null>(null);

  async function lookUp(barcode: string) {
    if (busy.current) {
      return;
    }
    busy.current = true;
    setLooking(true);
    setError(null);
    try {
      const product = await findProduct(barcode);
      // The ID is chosen once, so pressing Save again after a lost reply adds nothing.
      setScanned({ id: randomUUID(), product });
      setTyped("");
    } catch (e) {
      setError(`${(e as Error).message}\n${barcode}`);
      rejected.current = { barcode, at: Date.now() };
    }
    setLooking(false);
    busy.current = false;
  }

  function onScan(barcode: string) {
    const recent = [lastAdded, rejected.current].some(
      (seen) => seen?.barcode === barcode && Date.now() - seen.at < RESCAN_DELAY_MS,
    );
    if (!recent) {
      lookUp(barcode);
    }
  }

  if (scanned) {
    return (
      <DetailsForm
        key={scanned.id}
        {...scanned}
        onCancel={() => setScanned(null)}
        onSaved={(barcode) => {
          setLastAdded({ name: scanned.product.name, barcode, at: Date.now() });
          setScanned(null);
        }}
      />
    );
  }

  return (
    <Screen top>
      {lastAdded ? <Body>✓ Added {lastAdded.name}</Body> : null}

      {/* Browsers cannot reliably read retail barcodes, so the preview types them. */}
      {Platform.OS === "web" ? (
        <Body muted>Scanning works on the phone. Here, type the barcode.</Body>
      ) : (
        <Scanner torch={torch} onToggleTorch={() => setTorch(!torch)} onScan={onScan} />
      )}

      <Body muted>{looking ? "Looking up…" : "Point the camera at a barcode."}</Body>
      <ErrorText>{error}</ErrorText>

      <Field
        label="Or type the barcode"
        value={typed}
        onChangeText={setTyped}
        keyboardType="number-pad"
        maxLength={14}
        onSubmitEditing={() => typed && lookUp(typed)}
      />
      <Button title="Look up" onPress={() => lookUp(typed)} busy={looking} disabled={!typed} />
      <Button title="Done" variant="link" onPress={() => router.back()} />
    </Screen>
  );
}

type ScannerProps = {
  torch: boolean;
  onToggleTorch: () => void;
  onScan: (barcode: string) => void;
};

function Scanner({ torch, onToggleTorch, onScan }: ScannerProps) {
  const [permission, requestPermission] = useCameraPermissions();

  if (!permission) {
    return null;
  }

  if (!permission.granted) {
    return (
      <Card>
        <Body>Allow the camera to scan barcodes.</Body>
        {permission.canAskAgain ? (
          <Button title="Allow camera" onPress={requestPermission} />
        ) : (
          <Body muted>Turn the camera on for this app in the phone&apos;s settings.</Body>
        )}
      </Card>
    );
  }

  return (
    <View style={styles.gap}>
      <View style={styles.frame}>
        <CameraView
          style={styles.fill}
          enableTorch={torch}
          barcodeScannerSettings={{ barcodeTypes: BARCODE_TYPES }}
          onBarcodeScanned={({ data }) => onScan(data)}
        />
      </View>
      <Button title={torch ? "Light off" : "Light on"} variant="link" onPress={onToggleTorch} />
    </View>
  );
}

type DetailsProps = Scanned & {
  onCancel: () => void;
  onSaved: (barcode: string) => void;
};

function DetailsForm({ id, product, onCancel, onSaved }: DetailsProps) {
  const [date, setDate] = useState<string | null>(null);
  const [quantity, setQuantity] = useState(1);

  const save = useSubmit(async () => {
    if (date) {
      await addItem(id, product.barcode, date, quantity);
      onSaved(product.barcode);
    }
  });

  return (
    <Screen top>
      <ProductSummary product={product} />
      <ExpiryField value={date} onChange={setDate} autoOpen />
      <Quantity value={quantity} onChange={setQuantity} />
      <ErrorText>{save.error}</ErrorText>
      <Button title="Save" onPress={save.submit} busy={save.busy} disabled={!date} />
      <Button title="Cancel" variant="link" onPress={onCancel} />
    </Screen>
  );
}

const styles = StyleSheet.create({
  fill: { flex: 1 },
  gap: { gap: 4 },
  frame: { height: 240, borderRadius: 12, overflow: "hidden" },
});
