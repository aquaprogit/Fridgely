# CLAUDE.md

## Project

Name: **Fridgely**. The scope is all stored food, not only what is in the fridge.

An application with two purposes:

1. **Food inventory:** track food that has been bought and notify before it expires.
2. **Recipes:** keep recipes for dishes.

Possible later features:

- Suggest what can be cooked from the current inventory.
- Suggest what to buy to cook a chosen dish.

## Main flow: adding products

Products are added while shopping, in the store:

1. Scan the product barcode.
2. Enter the expiry date by hand.

Design implications:

- This flow has to be quick to do on a phone, one product after another.
- Retail barcodes (EAN/UPC) identify the product but normally carry no expiry date.
- Product names come from Open Food Facts (decided). It is the only source for now, so an unknown barcode cannot be added yet.
- Planned: manual entry as the fallback for unknown barcodes, stored in our own products table with name, barcode, nutrition, package amount and similar.
- Product names stay as on the packaging. Non-English ones get their most specific English category in brackets, because Open Food Facts' English names are often missing or untranslated.
- The app must credit Open Food Facts where it shows their data (ODbL).
- The same product can be in the inventory several times with different expiry dates, so keep the product (barcode, name) separate from the inventory item (expiry date, quantity).

## Users and families

- Multi-user and open to anyone. During development only the author's household uses it.
- A user creates a new family or joins an existing one with an invite code.
- One family per user at first, but the database model must allow more later.
- Inventory and recipes are shared within a family. Every query must be scoped to the caller's family, so one family can never read or change another's data.

## Sign-in

Email and password first. Google and Apple sign-in later.

## Stack

- `mobile/`: React Native with Expo and TypeScript (Android and iOS). Read `mobile/AGENTS.md` before changing it.
- `server/`: ASP.NET Core Web API on .NET 10, EF Core, PostgreSQL.
- The server holds the data and syncs it between devices.
- Server code reads and writes tables through `IRepository<T>`, not `AppDbContext`.
- The app queues added products when offline, with client-generated IDs so a retried upload does not create duplicates.
- Expiry notifications: a daily server job sends push notifications to the family's phones.

## Commands

See `README.md` for running and testing both parts.

## Current state

The server has sign-up and sign-in (Identity bearer tokens), families (create, join by invite code), barcode lookup, the inventory API (with nutrition, using part of an item with undo, and whether removed food was eaten or thrown away) and a daily expiry reminder job sending through Expo push. The app has sign-in, families, the inventory list with search, filters and a week strip of day dots, adding by barcode scan and an expiry date picker, item details with nutrition, using part of an item with undo, marking it finished or thrown away, and editing items. Light and dark mode. It also runs in a browser as a development preview, where barcodes are typed. Push works on Android through a development build (see `README.md`); it has not been set up for iOS, which needs a paid Apple Developer account. Not built: offline queue, manual products, reminder settings, recipes, leaving a family, changing the invite code, password reset emails.

## Open decisions

- Server hosting (needed before the app can be used in a shop; until then it is tested at home over Wi-Fi). When hosting, persist the Data Protection keys, or every deploy signs everyone out.
