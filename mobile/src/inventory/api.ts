import { request } from "@/api/client";

/** Per 100 g or 100 ml. Energy in kcal, the rest in grams. Null when unknown. */
export type Nutrition = {
  energyKcal: number | null;
  proteins: number | null;
  fat: number | null;
  saturatedFat: number | null;
  carbohydrates: number | null;
  sugars: number | null;
  fiber: number | null;
  salt: number | null;
  water: number | null;
};

export type Product = {
  barcode: string;
  name: string;
  brand: string | null;
  packageSize: string | null;
  imageUrl: string | null;
  /** Set when the name is not in English. */
  englishCategory: string | null;
  /** The package's contents as a number, in `packageUnit`. */
  packageAmount: number | null;
  packageUnit: "g" | "ml" | null;
  /** "a" to "e". */
  nutriScore: string | null;
  nutrition: Nutrition | null;
};

export type Item = {
  id: string;
  product: Product;
  expiresOn: string;
  /** Packages left. A fraction is an opened package; 0 once used up. */
  quantity: number;
};

export function listItems() {
  return request<Item[]>("/inventory");
}

/** Also reads the product's nutrition, the first time, if the server never had it. */
export function getItem(id: string) {
  return request<Item>(`/inventory/${id}`);
}

export function findProduct(barcode: string) {
  return request<Product>(`/products/${encodeURIComponent(barcode)}`);
}

/** `id` is made by the app, so sending the same item again adds nothing. */
export function addItem(id: string, barcode: string, expiresOn: string, quantity: number) {
  return request<Item>(`/inventory/${id}`, {
    method: "PUT",
    body: { barcode, expiresOn, quantity },
  });
}

export function updateItem(id: string, expiresOn: string, quantity: number) {
  return request<Item>(`/inventory/${id}`, { method: "PATCH", body: { expiresOn, quantity } });
}

/** `useId` is made by the app, so sending the same use again subtracts nothing more. */
export function recordUse(id: string, useId: string, amount: number) {
  return request<Item>(`/inventory/${id}/uses/${useId}`, { method: "PUT", body: { amount } });
}

export function undoUse(id: string, useId: string) {
  return request<Item>(`/inventory/${id}/uses/${useId}`, { method: "DELETE" });
}

export function throwAway(id: string) {
  return request<void>(`/inventory/${id}?reason=discarded`, { method: "DELETE" });
}
