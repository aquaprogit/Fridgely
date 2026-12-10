import { request } from "@/api/client";

export type Product = {
  barcode: string;
  name: string;
  brand: string | null;
  packageSize: string | null;
  imageUrl: string | null;
  /** Set when the name is not in English. */
  englishCategory: string | null;
};

export type Item = {
  id: string;
  product: Product;
  expiresOn: string;
  quantity: number;
};

export function listItems() {
  return request<Item[]>("/inventory");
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

export function removeItem(id: string) {
  return request<void>(`/inventory/${id}`, { method: "DELETE" });
}
