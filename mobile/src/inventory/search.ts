import type { Item } from "./api";
import { isOpened } from "./amounts";
import { daysUntil } from "./dates";

export type Filter =
  | { kind: "all" }
  | { kind: "soon" }
  | { kind: "expired" }
  | { kind: "opened" }
  | { kind: "day"; date: string };

/** Within this many days counts as "use soon", as the reminders do. */
export const SOON_DAYS = 3;

export function matchesFilter(item: Item, filter: Filter, today = new Date()) {
  const days = daysUntil(item.expiresOn, today);
  switch (filter.kind) {
    case "all":
      return true;
    case "soon":
      return days >= 0 && days <= SOON_DAYS;
    case "expired":
      return days < 0;
    case "opened":
      return isOpened(item.quantity);
    case "day":
      return item.expiresOn === filter.date;
  }
}

/** Lower case without accents, so "mleko" finds "Mléko". */
function fold(text: string) {
  return text.normalize("NFD").replace(/\p{M}/gu, "").toLocaleLowerCase();
}

/** Every word typed must appear in the name, brand or English category. */
export function matchesSearch(item: Item, query: string) {
  const words = fold(query).split(/\s+/).filter(Boolean);
  const { name, brand, englishCategory } = item.product;
  const haystack = fold([name, brand, englishCategory].filter(Boolean).join(" "));
  return words.every((word) => haystack.includes(word));
}
