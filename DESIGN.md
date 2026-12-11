---
name: Fridgely
description: A household's shared food inventory, each item wearing the kitchen day-dot sticker of the weekday it expires.
colors:
  background: "#F3F6F4"
  surface: "#FFFFFF"
  control: "#E7EDE9"
  ink: "#17201A"
  muted: "#5B665F"
  border: "#D8E0DA"
  accent: "#1F7A45"
  accent-soft: "#DCEFE3"
  on-accent: "#FFFFFF"
  danger: "#B3261E"
  danger-soft: "#FBE3E0"
  warning: "#8A5300"
  warning-soft: "#FFEFC7"
  background-dark: "#0E1310"
  surface-dark: "#192019"
  control-dark: "#242C26"
  ink-dark: "#EDF2EE"
  muted-dark: "#A2ADA5"
  border-dark: "#2F3831"
  accent-dark: "#6CD196"
  accent-soft-dark: "#1D3626"
  on-accent-dark: "#0A2214"
  danger-dark: "#FF8A80"
  danger-soft-dark: "#3C1E1B"
  warning-dark: "#FFC266"
  warning-soft-dark: "#3A2D10"
  dot-sunday: "#1F2421"
  dot-monday: "#2B6CB0"
  dot-tuesday: "#F4C20D"
  dot-wednesday: "#D93A2B"
  dot-thursday: "#7A4A2A"
  dot-friday: "#2F9E44"
  dot-saturday: "#F08C00"
  dot-ink: "#1F2421"
  dot-sunday-inverted: "#E7EBE8"
typography:
  display:
    fontFamily: "system-ui, -apple-system, Roboto, sans-serif"
    fontSize: "32px"
    fontWeight: 700
    letterSpacing: "-0.4px"
  headline:
    fontFamily: "system-ui, -apple-system, Roboto, sans-serif"
    fontSize: "24px"
    fontWeight: 700
    lineHeight: "30px"
  headline-product:
    fontFamily: "system-ui, -apple-system, Roboto, sans-serif"
    fontSize: "22px"
    fontWeight: 700
    lineHeight: "28px"
  title:
    fontFamily: "system-ui, -apple-system, Roboto, sans-serif"
    fontSize: "20px"
    fontWeight: 700
  item-name:
    fontFamily: "system-ui, -apple-system, Roboto, sans-serif"
    fontSize: "16px"
    fontWeight: 600
    lineHeight: "21px"
  body:
    fontFamily: "system-ui, -apple-system, Roboto, sans-serif"
    fontSize: "16px"
    fontWeight: 400
    lineHeight: "22px"
  label:
    fontFamily: "system-ui, -apple-system, Roboto, sans-serif"
    fontSize: "15px"
    fontWeight: 500
    fontFeature: "tnum"
  detail:
    fontFamily: "system-ui, -apple-system, Roboto, sans-serif"
    fontSize: "14px"
    fontWeight: 400
    lineHeight: "19px"
  pill:
    fontFamily: "system-ui, -apple-system, Roboto, sans-serif"
    fontSize: "13px"
    fontWeight: 700
  dot:
    fontFamily: "system-ui, -apple-system, Roboto, sans-serif"
    fontSize: "40% of the dot"
    fontWeight: 800
    letterSpacing: "-0.2px"
  caption:
    fontFamily: "system-ui, -apple-system, Roboto, sans-serif"
    fontSize: "12px"
    fontWeight: 400
rounded:
  jar: "4px"
  control: "12px"
  bar: "14px"
  card: "16px"
  photo: "20% of its size"
  full: "9999px"
spacing:
  xs: "4px"
  sm: "8px"
  list: "10px"
  card-inner: "12px"
  md: "16px"
  lg: "24px"
components:
  item-card:
    backgroundColor: "{colors.surface}"
    textColor: "{colors.ink}"
    rounded: "{rounded.card}"
    padding: "12px"
  card:
    backgroundColor: "{colors.surface}"
    textColor: "{colors.ink}"
    rounded: "{rounded.card}"
    padding: "16px"
  button-primary:
    backgroundColor: "{colors.accent}"
    textColor: "{colors.on-accent}"
    rounded: "{rounded.control}"
    padding: "0 16px"
    height: "48px"
  button-tonal:
    backgroundColor: "{colors.accent-soft}"
    textColor: "{colors.accent}"
    rounded: "{rounded.control}"
    height: "48px"
  button-danger:
    backgroundColor: "{colors.danger-soft}"
    textColor: "{colors.danger}"
    rounded: "{rounded.control}"
    height: "48px"
  button-link:
    textColor: "{colors.accent}"
    height: "48px"
  quick-use:
    backgroundColor: "{colors.accent-soft}"
    textColor: "{colors.accent}"
    rounded: "{rounded.control}"
    height: "52px"
  quick-use-selected:
    backgroundColor: "{colors.ink}"
    textColor: "{colors.background}"
  chip:
    backgroundColor: "{colors.control}"
    textColor: "{colors.ink}"
    typography: "{typography.label}"
    rounded: "{rounded.full}"
    padding: "0 14px"
    height: "34px"
  chip-selected:
    backgroundColor: "{colors.ink}"
    textColor: "{colors.background}"
  search-field:
    backgroundColor: "{colors.control}"
    textColor: "{colors.ink}"
    rounded: "{rounded.control}"
    padding: "0 12px"
    height: "44px"
  expiry-pill-urgent:
    backgroundColor: "{colors.danger-soft}"
    textColor: "{colors.danger}"
    typography: "{typography.pill}"
    rounded: "{rounded.full}"
    padding: "4px 10px"
  expiry-pill-soon:
    backgroundColor: "{colors.warning-soft}"
    textColor: "{colors.warning}"
    typography: "{typography.pill}"
    rounded: "{rounded.full}"
    padding: "4px 10px"
  day-dot:
    rounded: "{rounded.full}"
    typography: "{typography.dot}"
    size: "22px"
  week-day-cell:
    rounded: "{rounded.bar}"
    padding: "6px 0"
    width: "44px"
  snackbar:
    backgroundColor: "{colors.ink}"
    textColor: "{colors.background}"
    rounded: "{rounded.bar}"
    padding: "0 6px 0 16px"
    height: "52px"
  fab:
    backgroundColor: "{colors.accent}"
    textColor: "{colors.on-accent}"
    rounded: "{rounded.card}"
    padding: "0 20px"
    height: "56px"
---

# Design System: Fridgely

## Overview

**Creative North Star: "The Day-Dot Shelf"**

Fridgely is the familiar food-inventory list, built to the craft of Things 3 and Apple Reminders, with one borrowed object from restaurant kitchens: the coloured day-dot sticker that marks the weekday a container's food expires. Everything around the sticker stays calm and native. The ground is a pale green-grey, items sit on white rounded cards (tonal surfaces in dark mode), the type is the platform's own, and a single green carries every action. The sticker is the only place many colours appear, so it reads at a glance, the way it does on a walk-in shelf.

Urgency is stated once and only when it matters. A small red pill says "Expired" or "Today", an amber pill counts the next three days, and anything later shows a quiet grey date. The list itself leads with what to eat first, so order and the pill do the work and nothing else shouts.

The system refuses the anonymous template card stack where only a pill says anything, and it refuses anything cartoonish, clinical or busy. Light and dark mode are both first-class: dark mode keeps the same structure and separates layers by tone rather than shadow.

**Key Characteristics:**
- One green action colour; red and amber only for expiry urgency and destructive actions.
- Seven fixed weekday sticker colours, always round, always carrying the weekday's two-letter initial.
- White rounded cards (16px) on a pale green-grey ground, hairline borders, a barely-there shadow in light mode only.
- Platform system type, bold for headings and figures, tabular numerals wherever counts and amounts line up.
- Fill-based controls (control grey or soft green) rather than outlined ones.

## Colors

A near-neutral green-tinted base with one deep kitchen green for action, two urgency tones, and a separate, fixed set of seven weekday sticker colours.

### Primary
- **Kitchen Green** (#1F7A45 light, #6CD196 dark): the only action colour. Primary buttons, the Scan FAB, header actions ("Edit"), icon buttons, link buttons, the package meter fill, the "View or correct" link.
- **Herb Wash** (#DCEFE3 light, #1D3626 dark): tonal fill for frequent secondary actions (quick-use ¼ / ½ / 1 pack / Other, "Finished"). Text on it is Kitchen Green.
- **On Green** (#FFFFFF light, #0A2214 dark): text and icons on Kitchen Green.

### Urgency
- **Spoiled Red** (#B3261E light, #FF8A80 dark) on **Red Wash** (#FBE3E0 / #3C1E1B): expired or expiring today, the "Thrown away" button, the throw-away confirmation border, error text.
- **Amber Shelf** (#8A5300 light, #FFC266 dark) on **Amber Wash** (#FFEFC7 / #3A2D10): expiring in one to three days.

### Neutral
- **Fridge Light** (#F3F6F4 / #0E1310): the screen ground and navigation header background.
- **Card White** (#FFFFFF / #192019): cards and item rows.
- **Control Grey** (#E7EDE9 / #242C26): search field, unselected chips, amount field, quantity steppers, photo placeholder, package-meter jars, today's cell in the week strip, skeleton blocks.
- **Ink** (#17201A / #EDF2EE): primary text, and the fill of selected chips, the selected quick-use button and the snackbar.
- **Muted** (#5B665F / #A2ADA5): secondary text, placeholders, units, credits, idle icons.
- **Hairline** (#D8E0DA / #2F3831): card borders and nutrition row dividers.

### Day Dots
The weekday stickers, Sunday to Saturday: Sunday black (#1F2421), Monday blue (#2B6CB0), Tuesday yellow (#F4C20D), Wednesday red (#D93A2B), Thursday brown (#7A4A2A), Friday green (#2F9E44), Saturday orange (#F08C00). Text is white, except dark ink (#1F2421) on Tuesday and Saturday. In dark mode Sunday inverts to a pale sticker (#E7EBE8) with dark ink, since a black dot would vanish.

### Named Rules
**The Sticker Owns the Rainbow Rule.** The seven day-dot colours appear only on day dots. They never signal urgency, categories or state, and no other UI element uses a palette of many colours. (Nutri-Score's A to E colours are the scheme's own and appear only inside the Nutri-Score badge.)

**The One Green Rule.** Kitchen Green is the single action colour. A second accent is a defect.

**The Ink Inversion Rule.** "Selected" and "transient overlay" are shown by inverting to an Ink fill with background-coloured text (selected chip, selected quick-use, snackbar), never by a new colour.

## Typography

**Display / Body / Label Font:** the platform system face (San Francisco on iOS, Roboto on Android, system-ui in the browser). No custom fonts; the character comes from weight, tight tracking on the big title, and tabular numerals.

### Hierarchy
- **Display** (700, 32px, -0.4px tracking): the screen title, such as "Kitchen". One per screen.
- **Headline** (700, 24px / 30px): the amount left on the item screen ("154 g left").
- **Headline Product** (700, 22px / 28px): the product name at the top of the item screen.
- **Title** (700, 20px): card titles ("Nutrition", "Nothing here yet") and nutrition key figures (with tabular numerals).
- **Item Name** (600, 16px / 21px): product names in list cards and summaries, up to two lines.
- **Body** (400, 16px / 22px): running text, field values, the expiry line on the item screen (500).
- **Label** (500, 15px, tabular numerals): chip labels with their counts; snackbar message and nutrition rows use 15px regular.
- **Detail** (400, 14px / 19px): amount left under a list item, the plain later date, "per 100 g".
- **Pill** (700, 13px): urgency pills, week-strip counts (700 when non-zero, 400 for "–").
- **Dot** (800, 40% of the dot's size, -0.2px): the weekday initial inside a day dot.
- **Caption** (400, 12px to 13px): Open Food Facts credits.

### Named Rules
**The Tabular Count Rule.** Any number that sits beside another number (chip counts, week counts, quantities, nutrition figures, dates in the list) uses tabular numerals.

## Layout

Single phone-width column, capped at 420px and centred so the browser preview stays phone-shaped. Screens with a header start at the top with 16px padding; the inventory list is headerless and starts below the status bar with the large title; centred standalone screens use 24px padding.

- Column gap between blocks: 16px.
- List of item cards: 10px gap.
- Item card: 12px padding, 14px between photo and text.
- Card internal gap: 8px; card padding 16px.
- Chip row: 8px gap, scrolls horizontally edge to edge (bleeds the 16px screen padding).
- Week strip: seven 44px-wide cells spread across the column.
- Overlays (FAB, snackbar) reserve 96px at the end of the scroll content. The FAB sits 20px from the right and 24px from the bottom; the snackbar docks 16px from the bottom.
- Touch targets are at least 44px (icon buttons, steppers, snackbar action); primary buttons 48px; quick-use buttons 52px. Chips are 34px tall with 8px vertical hit slop.

Platform adaptation: on iOS, Add is a "+" icon button in the title row; on Android and the browser it is the green "Scan" FAB.

## Elevation & Depth

Mostly flat with tonal layering. Cards lift with a hairline border plus a faint ambient shadow in light mode; dark mode drops the shadow entirely and separates surfaces by tone (#0E1310 ground, #192019 card, #242C26 control). The one stronger shadow belongs to the floating Scan button.

**Shadow Vocabulary**
- **card-lift** (`0 1px 3px rgba(23, 32, 26, 0.08)`, light mode only): cards and item rows.
- **fab-float** (`0 4px 12px rgba(0, 0, 0, 0.2)`): the floating Scan button.

### Named Rules
**The Tone in the Dark Rule.** In dark mode nothing casts a shadow; a layer is lighter than the one below it or it is the same layer.

## Shapes

Soft, consistent rounding with full circles reserved for stickers and pills.

- **Cards and item rows:** 16px radius, hairline border.
- **Controls** (buttons, search, amount field, quick-use, steppers, the throw-away confirmation): 12px radius.
- **Snackbar and week-strip cells:** 14px radius.
- **Chips and urgency pills:** fully rounded.
- **Product photos:** radius at 20% of the photo's size (56px in lists, 88px on the item screen), so the corner scales with the image.
- **Day dots:** perfect circles with a 2px ring in the card surface colour, so a dot overlapping a photo reads as a sticker placed on it (anchored 6px past the photo's bottom-right corner).
- **Package-meter jars:** 16 x 30px, 4px radius, filled from the bottom.

## Components

### Item Card (signature)
*A product row that wears its expiry sticker.* Card White, 16px radius, 12px padding, hairline border and card-lift. Left: the 56px product photo with its 22px day dot stuck on the bottom-right corner. Middle: item name (two lines max) over the amount left in Detail/Muted. Right: an urgency pill when expiry is three days away or less, otherwise the short date in muted tabular Detail. Pressed: opacity 0.75. Loading: the same card with Control Grey skeleton blocks.

### Day Dot (signature)
*The kitchen sticker.* A circle in the weekday's colour with its two-letter initial (Su, Mo, Tu, We, Th, Fr, Sa) in heavy type, ringed 2px in the surface colour. Sizes in use: 22px on item cards, 28px beside the expiry line on the item screen, 30px in the week strip. Decorative to screen readers; the surrounding control speaks the weekday and date.

### Week Strip (signature)
*The next seven days as stickers.* Seven cells, each a 30px day dot over the count of items expiring that day ("–" when none, muted). Today's cell has a Control Grey fill; a selected day gets a 1.5px Ink border and filters the list. Tapping it again clears the filter. Pressed: opacity 0.6.

### Expiry Pill
*Urgency stated once.* Fully rounded, 4px x 10px padding, Pill type. Red Wash with Spoiled Red text for "Expired" and "Today"; Amber Wash with Amber Shelf text for "Tomorrow" and "In N days" up to three days. Beyond that, no pill.

### Buttons
*Filled, never outlined.* 48px tall, 12px radius, 16px horizontal padding, 16px semibold label.
- **Primary:** Kitchen Green fill, On Green text. One per screen, for its main action.
- **Tonal:** Herb Wash fill, Kitchen Green text. Frequent secondary actions ("Finished", "Back to the list").
- **Danger:** Red Wash fill, Spoiled Red text. Only "Thrown away" / "Throw away".
- **Link:** transparent, Kitchen Green text ("Try again", "Show everything", "Keep it").
- States: pressed opacity 0.7; disabled opacity 0.45; busy swaps the label for a spinner in the text colour.

### Quick-Use Buttons
*One tap per common amount.* A row of equal-width 52px Herb Wash buttons with 18px bold Kitchen Green labels (¼, ½, 1 pack, Other). "Other" inverts to Ink when its custom-amount panel is open. Disabled (amount larger than what is left, or busy): opacity 0.4.

### Chips
*Filters, one of a row.* 34px tall, fully rounded, 14px horizontal padding, Label type. Unselected: Control Grey fill, Ink label with a muted count. Selected: Ink fill with background-coloured label and count. Pressed: opacity 0.7. Also used as the unit / "% of a package" toggle in the custom amount panel.

### Search and Amount Fields
*Fill shows where typing goes.* Control Grey fill, no border, 12px radius. Search is 44px with a 20px muted magnifier and a clear button when non-empty; the amount field is 52px with 20px semibold input and a muted unit suffix. The browser focus outline is removed because the fill already marks the field.

### Cards
*Content panels.* Card White, 16px radius, 16px padding, 8px internal gap, hairline border, card-lift. Used for the amount-left panel with quick-use and finish actions, the nutrition panel, the quantity stepper and empty states.

### Nutrition Card
*Only what is known.* Title "Nutrition" with "per 100 g / 100 ml" in muted Detail; up to four key figures in a row (20px bold tabular value, 13px muted unit and label); then hairline-divided rows for the rest, "of which saturated" indented 12px in muted. Missing values are omitted, never zero. A Nutri-Score row uses the official A to E colours (inactive grades at 40% opacity, the active grade enlarged). The card ends with the Open Food Facts credit and a Kitchen Green "View or correct" link.

### Package Meter
*Each package as a small jar.* Up to five Control Grey jars, each filled from the bottom in Kitchen Green to what is left of it, plus a muted "+N" for more. Decorative; the amount-left headline carries the meaning.

### Snackbar
*Confirm and offer Undo.* Docked at the bottom, max 420px, 52px min height, 14px radius, Ink fill with background-coloured 15px text and a 15px bold Herb Wash "Undo" action (44px target). Enters with a 200ms fade and 16px rise (instant when reduce motion is on), stays 6 seconds, and is announced to screen readers.

### Scan FAB (Android and browser)
*The add action, always in reach.* 56px tall, 16px radius, 20px horizontal padding, Kitchen Green with a barcode icon and the bold "Scan" label in On Green, fab-float shadow. Pressed: opacity 0.85.

### Navigation
Native stack headers on the Fridge Light background with no title on the item screen and its shadow hidden; the right-hand header action is 17px semibold Kitchen Green text. Icons are SF Symbols on iOS and Material Symbols on Android and the browser, 22px by default, tinted Kitchen Green when actionable and Muted when not.

### Not yet migrated
Sign-in, register, family, family setup and add still use the older generic components (the outlined `Field` with a surface fill and border, plain cards) and only inherit the colour tokens. Restyle them to this system rather than copying their patterns.

## Do's and Don'ts

### Do:
- **Do** keep Kitchen Green (#1F7A45 / #6CD196) as the only action colour, with Herb Wash (#DCEFE3 / #1D3626) for frequent secondary actions.
- **Do** show urgency only within three days: Red Wash pill for expired or today, Amber Wash pill for one to three days, a muted short date otherwise.
- **Do** give every expiry date its day dot in the fixed weekday colour with its two-letter initial, ringed 2px in the surface colour.
- **Do** invert Sunday's dot to #E7EBE8 with #1F2421 text in dark mode.
- **Do** mark selection by inverting to an Ink fill, as chips and the "Other" quick-use do.
- **Do** use 16px-radius cards with a hairline border on the #F3F6F4 ground, and drop the shadow in dark mode.
- **Do** use tabular numerals for counts, amounts, dates and nutrition figures.
- **Do** credit Open Food Facts wherever its data shows, in muted 12px to 13px type.
- **Do** keep touch targets at least 44px, and 48px to 52px for the main actions.

### Don't:
- **Don't** use day-dot colours for anything but day dots, and never reassign a weekday's colour.
- **Don't** add a second accent colour or colour-code categories.
- **Don't** put a pill on items more than three days away.
- **Don't** outline buttons or fields in the inventory screens; controls are filled (Control Grey or Herb Wash).
- **Don't** add shadows in dark mode or anything heavier than card-lift on cards in light mode.
- **Don't** put small uppercase labels above values (such as "LEFT" or "USE"); the headline and the question line carry the meaning.
- **Don't** show unknown nutrition as zero or a placeholder; leave the row out.
- **Don't** load custom fonts; the system face is the system.
