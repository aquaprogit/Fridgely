import { router, useLocalSearchParams } from "expo-router";
import { useEffect, useState } from "react";

import { Body, Button, ErrorText, Screen, useSubmit } from "@/components/ui";
import { listItems, removeItem, updateItem, type Item } from "@/inventory/api";
import { ProductSummary, Quantity } from "@/inventory/components";
import { ExpiryField } from "@/inventory/expiry-field";

export default function ItemScreen() {
  const { id } = useLocalSearchParams<{ id: string }>();
  const [item, setItem] = useState<Item | null>(null);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    listItems().then(
      (items) => {
        const found = items.find((i) => i.id === id);
        setItem(found ?? null);
        setError(found ? null : "This item is no longer in the inventory.");
      },
      (e: Error) => setError(e.message),
    );
  }, [id]);

  if (!item) {
    return (
      <Screen top>
        {error ? <ErrorText>{error}</ErrorText> : <Body muted>Loading…</Body>}
      </Screen>
    );
  }

  return <EditForm item={item} />;
}

// The screen can be the first one open, for example after reloading the browser.
function leave() {
  if (router.canGoBack()) {
    router.back();
  } else {
    router.replace("/");
  }
}

function EditForm({ item }: { item: Item }) {
  const [date, setDate] = useState(item.expiresOn);
  const [quantity, setQuantity] = useState(item.quantity);

  const save = useSubmit(async () => {
    await updateItem(item.id, date, quantity);
    leave();
  });
  const remove = useSubmit(async () => {
    await removeItem(item.id);
    leave();
  });

  return (
    <Screen top>
      <ProductSummary product={item.product} />
      <ExpiryField value={date} onChange={setDate} />
      <Quantity value={quantity} onChange={setQuantity} />
      <ErrorText>{save.error ?? remove.error}</ErrorText>
      <Button title="Save" onPress={save.submit} busy={save.busy} />
      <Button
        title="Remove (used up or thrown away)"
        variant="link"
        onPress={remove.submit}
        busy={remove.busy}
      />
    </Screen>
  );
}
