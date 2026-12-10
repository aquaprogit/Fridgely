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
- Product names need a lookup source (Open Food Facts is a candidate, not yet decided) and a manual entry fallback for unknown barcodes.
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
- The app queues added products when offline, with client-generated IDs so a retried upload does not create duplicates.
- Expiry notifications: a daily server job sends push notifications to the family's phones.

## Commands

See `README.md` for running and testing both parts.

## Current state

The server has sign-up and sign-in (Identity bearer tokens) and families (create, join by invite code). Not built: leaving a family, changing the invite code, password reset emails, inventory, recipes. The app has sign-in, registration, create or join family and a family screen, and also runs in a browser as a development preview.

## Open decisions

- Server hosting (needed before the app can be used in a shop; until then it is tested at home over Wi-Fi). When hosting, persist the Data Protection keys, or every deploy signs everyone out.
