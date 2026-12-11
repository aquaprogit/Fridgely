// Calendar dates are "YYYY-MM-DD" strings, as the server sends them. No time zones involved.

const MONTHS = [
  "January", "February", "March", "April", "May", "June",
  "July", "August", "September", "October", "November", "December",
];

const DAY = 24 * 60 * 60 * 1000;

/** The phone's calendar day of a `Date`. */
export function fromDate(date: Date) {
  const two = (n: number) => String(n).padStart(2, "0");
  return `${date.getFullYear()}-${two(date.getMonth() + 1)}-${two(date.getDate())}`;
}

/** Noon, so that a clock change cannot move it to another day. */
export function toDate(iso: string) {
  const [year, month, day] = iso.split("-").map(Number);
  return new Date(year, month - 1, day, 12);
}

export function formatDate(iso: string) {
  const [year, month, day] = iso.split("-").map(Number);
  return `${day} ${MONTHS[month - 1]} ${year}`;
}

/** Whole days from today (in the phone's time zone) until the date. Negative once expired. */
export function daysUntil(iso: string, today = new Date()) {
  const [year, month, day] = iso.split("-").map(Number);
  const now = Date.UTC(today.getFullYear(), today.getMonth(), today.getDate());
  return Math.round((Date.UTC(year, month - 1, day) - now) / DAY);
}

export function describeExpiry(iso: string, today = new Date()) {
  const days = daysUntil(iso, today);
  if (days < -1) return `Expired ${-days} days ago`;
  if (days === -1) return "Expired yesterday";
  if (days === 0) return "Expires today";
  if (days === 1) return "Expires tomorrow";
  if (days <= 14) return `Expires in ${days} days`;
  return formatDate(iso);
}

/** 0 for Sunday to 6 for Saturday, as `Date.getDay()` counts. */
export function weekday(iso: string) {
  return toDate(iso).getDay();
}

/** The phone's calendar day, `days` from today. */
export function addDays(days: number, today = new Date()) {
  return fromDate(new Date(today.getFullYear(), today.getMonth(), today.getDate() + days, 12));
}

/** Short and calm, for later items: "Thu 18 Dec". */
export function formatShortDate(iso: string) {
  const date = toDate(iso);
  const day = ["Sun", "Mon", "Tue", "Wed", "Thu", "Fri", "Sat"][date.getDay()];
  const month = MONTHS[date.getMonth()].slice(0, 3);
  return `${day} ${date.getDate()} ${month}`;
}
