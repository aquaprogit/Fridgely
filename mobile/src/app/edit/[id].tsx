import { router, useLocalSearchParams } from "expo-router";
import { useEffect, useState } from "react";

import { Body, Button, ErrorText, Screen, useSubmit } from "@/components/ui";
import { getItem, updateItem, type Item } from "@/inventory/api";
import { ProductSummary, Quantity } from "@/inventory/components";
import { ExpiryField } from "@/inventory/expiry-field";

export default function EditScreen() {
  const { id } = useLocalSearchParams<{ id: string }>();
  const [item, setItem] = useState<Item | null>(null);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    getItem(id).then(setItem, (e: Error) => setError(e.message));
  }, [id]);

  if (!item) {
    return (
      <Screen top>{error ? <ErrorText>{error}</ErrorText> : <Body muted>Loading…</Body>}</Screen>
    );
  }

  return <EditForm item={item} />;
}

// The screen can be the first one open, for example after reloading the browser.
function leave(id: string) {
  if (router.canGoBack()) {
    router.back();
  } else {
    router.replace({ pathname: "/item/[id]", params: { id } });
  }
}

/** For correcting a mistake. Using food goes through the item screen, which can undo it. */
function EditForm({ item }: { item: Item }) {
  const [date, setDate] = useState(item.expiresOn);
  const [quantity, setQuantity] = useState(item.quantity);

  const save = useSubmit(async () => {
    await updateItem(item.id, date, quantity);
    leave(item.id);
  });

  return (
    <Screen top>
      <ProductSummary product={item.product} />
      <ExpiryField value={date} onChange={setDate} />
      <Quantity value={quantity} onChange={setQuantity} />
      <ErrorText>{save.error}</ErrorText>
      <Button title="Save" onPress={save.submit} busy={save.busy} />
    </Screen>
  );
}
