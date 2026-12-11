import type { Product } from "./api";

// Quantities count packages; a fraction is an opened package. The server keeps three decimals.

const FRACTIONS: [number, string][] = [
  [0.25, "¼"],
  [0.5, "½"],
  [0.75, "¾"],
];

export function roundAmount(value: number) {
  return Math.round(value * 1000) / 1000;
}

/** Up to one decimal, without a trailing ".0". */
export function formatNumber(value: number) {
  return String(Math.round(value * 10) / 10);
}

export function splitPackages(quantity: number) {
  const whole = Math.floor(roundAmount(quantity));
  return { whole, part: roundAmount(quantity - whole) };
}

/** Part of one package: "½", "120 g" when the package size is known, otherwise a percentage. */
export function describePart(part: number, product: Product) {
  const fraction = FRACTIONS.find(([value]) => Math.abs(value - part) < 0.005);
  if (fraction) {
    return fraction[1];
  }
  if (product.packageAmount && product.packageUnit) {
    return `${formatNumber(part * product.packageAmount)} ${product.packageUnit}`;
  }
  return `${Math.round(part * 100)}%`;
}

/** "400 g" from the parsed amount where known, which reads better than Open Food Facts' own text ("400.0 g"). */
export function packageLabel(product: Product) {
  return product.packageAmount && product.packageUnit
    ? `${formatNumber(product.packageAmount)} ${product.packageUnit}`
    : product.packageSize;
}

/** The first of the brands Open Food Facts lists, which is the one on the front. */
export function mainBrand(product: Product) {
  return product.brand?.split(",")[0].trim() || null;
}

/** How much is left, as a person would say it: "2 × 500 ml", "½ left", "1 full + 120 g open". */
export function describeLeft(quantity: number, product: Product) {
  const { whole, part } = splitPackages(quantity);

  if (whole === 0 && part === 0) {
    return "Used up";
  }
  if (part === 0) {
    const size = packageLabel(product);
    if (whole === 1) {
      return size ?? "1 package";
    }
    return size ? `${whole} × ${size}` : `${whole} packages`;
  }

  const open = describePart(part, product);
  return whole === 0 ? `${open} left` : `${whole} full + ${open} open`;
}

/** An amount used, for the confirmation: "Used ½", "Used 1 package", "Used 120 g". */
export function describeUse(amount: number, product: Product) {
  const { whole, part } = splitPackages(amount);
  if (part === 0) {
    return whole === 1 ? "Used 1 package" : `Used ${whole} packages`;
  }
  return whole === 0
    ? `Used ${describePart(part, product)}`
    : `Used ${whole} + ${describePart(part, product)} packages`;
}

export function isOpened(quantity: number) {
  return splitPackages(quantity).part > 0;
}
