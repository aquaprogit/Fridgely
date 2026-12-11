# Product

<!-- impeccable:product-schema 1 -->

## Platform

adaptive

## Users

A household sharing its food: everyone in a family sees and changes the same inventory. During development, only the author's household uses it; the app is meant to be open to anyone later.

Jobs, in the situations they happen:

- **In the shop:** add each product as it is bought (scan the barcode, enter the expiry date), one after another, quickly. Also check whether something is already at home before buying it.
- **Cooking at home:** at the fridge or stove, often one-handed, mark what was used (a whole package, half, a quarter, or a measured amount) or that something was finished or thrown away.
- **Planning meals:** sit down and browse what there is and what expires soon.
- **Checking nutrition:** look up protein, fat, carbohydrates (and more where known) per 100 g or 100 ml.

## Product Purpose

Track all stored food a household has bought (not only what is in the fridge) and warn before it expires, so less is wasted. Later: keep the family's recipes, suggest what can be cooked from what is at home, and what to buy for a chosen dish.

Success: the family trusts the inventory to match the real cupboards, because adding and using food is quick enough to keep it up to date.

## Positioning

Built around a household rather than one person: a shared inventory with partial use (an opened package half or a quarter left), daily expiry reminders to every phone in the family, and a record of whether food was eaten or thrown away.

## Operating Context

- A phone in one hand, in a shop aisle (poor signal is common) or in a kitchen.
- Daily push reminders from the server list what expires within a few days.
- Product data (names, images, package amounts, Nutri-Score, nutrition) comes from Open Food Facts and is often incomplete; non-English names get their English category in brackets.

## Capabilities and Constraints

- Expo / React Native app for Android and iOS, with a browser preview used during development (barcodes are typed there).
- Inventory items: product, expiry date, quantity in packages (a fraction is an opened package), use with undo, removal as eaten or thrown away.
- Nutrition is per 100 g or 100 ml; any value can be missing, and a missing value means unknown, not zero.
- Push works on Android through a development build; iOS is not set up (needs a paid Apple Developer account).
- Not built yet: offline queue, manual products for unknown barcodes, reminder settings, recipes.

## Brand Commitments

- Name: Fridgely.
- Product names are shown as on the packaging.
- Open Food Facts must be credited wherever its data is shown (ODbL).

## Evidence on Hand

Real product data from Open Food Facts during development. No testimonials, metrics or marketing content exist; do not invent any.

## Product Principles

1. Quick in the hand: the most frequent actions (add, use, finish) take as few taps as possible and work one-handed.
2. The inventory must stay trustworthy: actions are safe to retry, mistakes can be undone, and nothing is silently lost.
3. Show only what is known: missing product data is left out, never shown as zero or guessed.
4. Shared by the household: every family member sees the same state.

## Accessibility & Inclusion

No specific requirements established beyond platform accessibility (screen readers, dynamic type, sufficient contrast, adequate touch targets).
