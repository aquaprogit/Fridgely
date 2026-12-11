---
version: 1
slug: "mobile-src-app-index-tsx"
primary_target: "mobile/src/app/index.tsx"
related_targets: ["mobile/src/app/item/[id].tsx"]
---

# Inventory: list, item details, use

Scope: mobile/src/app/index.tsx (list with search and filters), mobile/src/app/item/[id].tsx (details, nutrition, use with undo, finish, throw away), mobile/src/app/edit/[id].tsx (expiry and quantity), shared tokens in mobile/src/components/theme.ts. Other screens pick up the tokens and are restyled later.

Mode: Operate. Platform: adaptive (Android and iOS, plus browser preview). Light and dark both first-class.

Audience and job: a household, one-handed in the kitchen (mark half used, finished, thrown away), planning meals (what expires soon), in the shop (do we have it?), checking nutrition.

Constraints: list leads with what to eat first; must not feel cartoonish, clinical, busy or like a generic template. Credit Open Food Facts where its data shows. Unknown nutrition is left out, never zero.

Craft bar: Things 3, Apple Reminders, Yuka.

## Direction contract

THESIS: The familiar fridge-inventory list, done at Things 3 / Reminders craft, where every item wears the restaurant-kitchen day-dot sticker of the weekday it expires; it refuses the template's anonymous card stack where only a pill says anything.

OWN-WORLD: Pale green-grey ground, white rounded cards (tonal surfaces in dark), system type, one green action colour. Urgency is a small pill: red for expired or today, amber within three days, nothing for later. Day dots are the seven kitchen sticker colours (Mon blue, Tue yellow, Wed red, Thu brown, Fri green, Sat orange, Sun black) as round stickers with the weekday initial.

STORY: Open the app, see what to eat first; find an item by search, filter, or tapping a day in the week strip; open it, see how much is left and its nutrition; use a quarter, half, a whole package or a custom amount, undo a slip from the snackbar, or mark it finished or thrown away.

FIRST VIEWPORT: Large "Kitchen" title with the family button, rounded search, filter chips (All, Use soon, Expired, Opened), a strip of the next seven days as day dots with counts (signature move, tappable to filter by day), then item cards: photo with its day dot on the corner, name, amount left, urgency pill. Add sits as a green FAB on Android and a header button on iOS.

FORM: The usual (canon), chosen on the decision page with the steer "combine with Day dots"; seed:4945ef1fcdc2c1b6.

FINISH: "unreviewed and undocumented is unfinished; this build ends with the finish review, the verdict, DESIGN.md, and every shipping raster carrying its provenance"
