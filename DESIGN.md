---
name: Oyatsu
description: A Japanese snack store packed like a bento box, sorted by where each snack comes from and what you can eat.
colors:
  rice-paper: "#fbf7f0"
  surface: "#ffffff"
  surface-2: "#f3ece2"
  ink: "#1c1412"
  ink-2: "#5e534c"
  ink-3: "#7a6e66"
  line: "#e6ddd2"
  ume-accent: "#c8314f"
  accent-ink: "#ffffff"
  accent-soft: "#f8dbe1"
  field: "#ffffff"
  lacquer: "#1c1412"
  lacquer-edge: "#3a2a25"
  beni: "#c2410c"
  sakura: "#b8336a"
  matcha: "#2f7a2c"
  shiso: "#6b3fa0"
  kinako: "#8a5a2b"
  sora: "#2563c9"
  ume: "#c8314f"
  on-compartment: "#ffffff"
  danger: "#b42318"
  ok: "#2f7a2c"
typography:
  display:
    fontFamily: "Zen Kaku Gothic New, Noto Kufi Arabic, Hiragino Sans, Yu Gothic, system-ui, sans-serif"
    fontSize: "clamp(2rem, 1.2rem + 3.2vw, 3.5rem)"
    fontWeight: 500
    lineHeight: 1.1
    letterSpacing: "-0.03em"
  headline:
    fontFamily: "Zen Kaku Gothic New, Noto Kufi Arabic, Hiragino Sans, Yu Gothic, system-ui, sans-serif"
    fontSize: "clamp(1.625rem, 1.2rem + 1.6vw, 2.25rem)"
    fontWeight: 700
    lineHeight: 1.15
    letterSpacing: "-0.02em"
  title:
    fontFamily: "Zen Kaku Gothic New, Noto Kufi Arabic, Hiragino Sans, Yu Gothic, system-ui, sans-serif"
    fontSize: "1.5rem"
    fontWeight: 700
    lineHeight: 1.15
    letterSpacing: "-0.02em"
  title-sm:
    fontFamily: "Zen Kaku Gothic New, Noto Kufi Arabic, Hiragino Sans, Yu Gothic, system-ui, sans-serif"
    fontSize: "1.1875rem"
    fontWeight: 700
    lineHeight: 1.15
  body:
    fontFamily: "Zen Kaku Gothic New, Noto Kufi Arabic, Hiragino Sans, Yu Gothic, system-ui, sans-serif"
    fontSize: "1rem"
    fontWeight: 400
    lineHeight: 1.6
  label:
    fontFamily: "Zen Kaku Gothic New, Noto Kufi Arabic, Hiragino Sans, Yu Gothic, system-ui, sans-serif"
    fontSize: "0.8125rem"
    fontWeight: 500
    lineHeight: 1.45
rounded:
  cell: "10px"
  card: "12px"
  box: "18px"
  control: "999px"
spacing:
  s1: "0.25rem"
  s2: "0.5rem"
  s3: "0.75rem"
  s4: "1rem"
  s5: "1.5rem"
  s6: "2rem"
  s7: "3rem"
  s8: "4rem"
  s9: "6rem"
components:
  button-primary:
    backgroundColor: "{colors.ink}"
    textColor: "{colors.rice-paper}"
    rounded: "{rounded.control}"
    padding: "0 1.5rem"
    height: "2.75rem"
  button-primary-hover:
    backgroundColor: "{colors.ume-accent}"
    textColor: "{colors.accent-ink}"
  button-ghost:
    backgroundColor: "transparent"
    textColor: "{colors.ink}"
    rounded: "{rounded.control}"
    padding: "0 1.5rem"
    height: "2.75rem"
  button-ghost-hover:
    backgroundColor: "{colors.surface-2}"
  add-to-cart:
    backgroundColor: "{colors.beni}"
    textColor: "{colors.on-compartment}"
    rounded: "{rounded.control}"
    padding: "0 1rem"
    height: "2.5rem"
  add-to-cart-feature:
    backgroundColor: "{colors.on-compartment}"
    textColor: "{colors.shiso}"
    rounded: "{rounded.control}"
    padding: "0 2rem"
    height: "3.25rem"
  bento-box:
    backgroundColor: "{colors.lacquer}"
    rounded: "{rounded.box}"
    padding: "0.75rem"
  compartment:
    backgroundColor: "{colors.matcha}"
    textColor: "{colors.on-compartment}"
    typography: "{typography.title-sm}"
    rounded: "{rounded.cell}"
    padding: "1rem"
    height: "10rem"
  compartment-feature:
    backgroundColor: "{colors.shiso}"
    textColor: "{colors.on-compartment}"
    typography: "{typography.title}"
    rounded: "{rounded.cell}"
    padding: "1.5rem"
  product-card-photo:
    backgroundColor: "{colors.surface-2}"
    rounded: "{rounded.card}"
  input:
    backgroundColor: "{colors.field}"
    textColor: "{colors.ink}"
    rounded: "{rounded.cell}"
    padding: "0.5rem 1rem"
    height: "2.875rem"
  search:
    backgroundColor: "{colors.surface}"
    textColor: "{colors.ink}"
    rounded: "{rounded.control}"
  panel:
    backgroundColor: "{colors.surface}"
    rounded: "{rounded.box}"
    padding: "1.5rem"
---

# Design System: Oyatsu

## Overview

**Creative North Star: "The Lacquer Bento"**

Oyatsu is packed like a bento: a dark lacquer box whose compartments each hold one bright thing. The store itself is light, a warm rice-paper ground with a light header and footer separated only by hairlines, so the lacquer box reads as the one dark, saturated object on the page. Inside it, a strict grid of compartments carries the colour: a featured snack you can buy in place, the aisles, the diets, the prefectures. Everything outside the box is quiet ink on paper, with one ume accent for links and focus.

Colour lives in compartments and photos, never in bars or badges. Products are photo cards with their prefecture (with its kanji) and diet written as plain text, not chips. Type is a single gothic family at two weights, with no display face: headlines are set at medium weight, and one phrase in the opening headline is picked out in ume at bold. Photos inside compartments are round cut-ins that tuck into the corner and turn slightly on hover.

The system serves light and dark themes and Arabic right-to-left layouts from the same tokens. Every layout property is logical, so `dir="rtl"` mirrors the store without separate rules.

**Key Characteristics:**
- Rice-paper ground; light header and footer marked by a 1px hairline, never a filled bar.
- One lacquer-black bento box per section, a strict grid of hue compartments with an 8–12px gap.
- Seven compartment hues (ume, beni, matcha, shiso, kinako, sora, sakura), each carrying white text.
- Zen Kaku Gothic New at 500/700 only; Noto Kufi Arabic leads in Arabic.
- Round photo cut-ins inside compartments; square, softly rounded photos on product cards.
- One accent (ume) for links, focus and the brand dot.

## Colors

A warm paper-and-ink neutral set holds the store; saturated food-named hues appear only inside the lacquer box and on the buy buttons they belong to.

### Primary
- **Ume Plum** (ume-accent): the single interface accent. Link hover, focus outlines, the search field's focus border, the wordmark dot, the bold phrase in the opening headline, selected filter and tab underlines, the current-language marker. In dark theme it lifts to a pink (#ff6b86) with dark ink on it.
- **Ume Soft** (accent-soft): text selection and the 3px focus halo around form fields.

### Secondary
The compartment hues. All carry white text (on-compartment) at 5:1 or better. Each aisle owns one, mapped in code from category to hue, and its add-to-cart buttons take the same hue:
- **Beni Ginger** (beni): Chips & Savory Snacks.
- **Sakura Pink** (sakura): Sweets & Chocolates.
- **Matcha Green** (matcha): Tea & Coffee; also the non-vegan diet compartment.
- **Shiso Purple** (shiso): Gummies & Candies, and always the featured-snack compartment.
- **Kinako Toast** (kinako): Cookies & Biscuits.
- **Sora Blue** (sora): the Vegan diet compartment.
- **Ume** (ume): the "By prefecture" compartment. Prefecture compartments cycle through all seven hues in a fixed order.

### Neutral
- **Rice Paper** (rice-paper): the page ground and the light header (92% opaque, blurred).
- **White Surface** (surface): panels, the cart summary, auth and account cards, the search field.
- **Warm Tray** (surface-2): photo placeholders, hover fills on tools and ghost buttons.
- **Soy Ink** (ink): body text, headings and the primary button fill.
- **Steeped Ink** (ink-2): secondary text, product facts, nav links at rest.
- **Faded Ink** (ink-3): hints, placeholders, notes, the demo footnote.
- **Hairline** (line): every 1px divider and border.
- **Field** (field): input backgrounds.
- **Lacquer** (lacquer) and **Lacquer Edge** (lacquer-edge): the bento box and its inner 1px edge. In dark theme the lacquer sinks to near-black (#0a0706) so the box still reads darker than the ground.
- **Danger** (danger) and **OK** (ok): form errors, failed add-to-cart, destructive actions; success notices.

### Named Rules
**The Colour-In-Compartments Rule.** Saturated hue appears only as a compartment fill, an add-to-cart fill in its aisle's hue, or a small aisle swatch beside an aisle title. Never as a header, footer, section band, badge or chip.

**The One Accent Rule.** Ume is the only interface accent. Links, focus and selection never take a compartment hue.

**The No Yellow Rule.** The palette has no yellow. Kinako is a toasted brown, not a gold; don't add a yellow hue to the cycle.

## Typography

**Display Font:** none (headlines use the body family at weight 500)
**Body Font:** Zen Kaku Gothic New (with Noto Kufi Arabic, Hiragino Sans, Yu Gothic, system-ui)
**Arabic Font:** Noto Kufi Arabic leads the stack when the page language is Arabic

**Character:** One clean Japanese gothic at two working weights. Medium for large headlines keeps them light; bold for titles, prices, names and buttons gives the store its firmness.

### Hierarchy
- **Display** (500, clamp(2rem → 3.5rem), 1.1): the opening headline, the product name on the details page, status pages. Max about 18–20ch.
- **Headline** (700, clamp(1.625rem → 2.25rem), 1.15): aisle titles, page and catalog heads, the prefecture section, auth titles.
- **Title** (700, 1.5rem, 1.15): the featured snack's name, account titles, empty-state titles.
- **Title Small** (700, 1.1875rem, 1.15): compartment names, prices, the cart summary title.
- **Body** (400, 1rem, 1.6): running text; descriptions capped at 60ch, prose at 65ch. Arabic body runs at 1.75.
- **Label** (500, 0.8125rem, 1.45): product facts (prefecture, diet), meta lines, hints, breadcrumbs, notes.

### Named Rules
**The No Display Face Rule.** There is no heavy or decorative display font. Headlines are the body family at 500; bold is reserved for one picked-out phrase, titles and prices.

**The Plain Headline Rule.** The opening headline highlights its phrase with colour and weight only (ume, 700), never a marker highlight, underline swash or background block.

**The Arabic Tracking Rule.** Arabic headings, the wordmark and display text use 0 letter-spacing; negative tracking breaks joined letters. Arabic display lines open up to 1.35 line-height.

**The Two Decimals Rule.** Prices always show two decimals in tabular figures (`$4.50`, never `$4.5`), set left-to-right even inside RTL pages.

## Layout

Content sits in a centred wrap capped at 80rem with a 1rem side gutter on phones and 2rem from 48rem up. Spacing runs on a 4px base (s1–s9: 0.25rem to 6rem); sections are separated by large vertical steps (s8–s9) rather than rules.

The bento is a strict grid: 2 columns on phones with rows of at least 9rem, 4 columns with 10rem rows from 48rem. The featured compartment spans 2×2; on wider screens its photo and body sit side by side. The prefecture bento runs 6 columns with 8rem rows. Aisles below the box are horizontal shelves of 11.5rem cards (14rem from 48rem) that scroll and snap; the full catalog switches the shelf to an auto-fill grid. The opening is one column on phones and a 1.3fr/1fr headline-and-search row from 64rem.

Inner pages use the same wrap: details is a two-column photo/info split from 56rem with a sticky photo; cart is lines plus a 20rem sticky summary from 60rem; admin forms put a main panel beside an 18rem side panel.

All positioning uses logical properties (inline/block start and end, margin-inline, padding-block), and directional icons flip under `dir="rtl"`.

### Named Rules
**The Logical Properties Rule.** Use logical properties only. No left/right margins, paddings or insets; RTL must mirror without overrides.

**The No Counts Rule.** The storefront never shows product counts on compartments, aisles or filters. The only count in the chrome is the shopper's own cart.

## Elevation & Depth

Mostly flat paper. Depth comes from the dark box sitting on light paper, not from stacked shadows. Two shadows exist: a soft low lift (shadow-1) for the details photo, the current account-nav item and empty states, and a deep drop (shadow-2) for the bento box and floating menus. Round photo cut-ins carry their own small drop so they read as placed objects. White panels (cart summary, auth card, account body, admin panels, table wrap) use a 1px hairline instead of a shadow.

### Shadow Vocabulary
- **Low lift** (`box-shadow: 0 1px 2px rgb(28 20 18 / 0.06), 0 4px 12px -4px rgb(28 20 18 / 0.12)`): resting lift for a single object on paper.
- **Box drop** (`box-shadow: 0 14px 32px -12px rgb(28 20 18 / 0.35)`): the lacquer box and dropdown panels.
- **Cut-in drop** (`box-shadow: 0 10px 24px -8px rgb(0 0 0 / 0.45)`): round photos inside compartments.

### Named Rules
**The Border-Or-Shadow Rule.** An element gets a 1px hairline or a shadow, never both. Panels take the hairline; floating or placed objects take the shadow.

## Shapes

Four radii, each tied to a role: 10px for compartments, inputs, cart thumbnails and notices; 12px for product-card photos and empty states; 18px for the bento box, the details photo and every white panel; fully round (999px) for buttons, the search field, the language toggle and quantity steppers. Photos inside compartments are always circles (aspect 1, 50% radius) that bleed off the inline-end, block-end corner. Product-card photos are square crops. Focus outlines are 2px ume with a 3px offset and a 6px radius.

## Components

### Buttons
Firm, inked and pill-shaped.
- **Shape:** fully round (999px), at least 2.75rem tall.
- **Primary:** ink fill with rice-paper text, bold, 1.5rem inline padding. Hover turns the fill ume with white text; press nudges down 1px.
- **Ghost:** transparent with a 1px ink border; hover fills with Warm Tray.
- **Danger:** danger fill, white text; hover darkens 15%.
- **Disabled:** 45% opacity, not-allowed cursor.

### Add to Cart
The one buy button. A pill in its aisle's hue with white text (2.5rem tall, "+ Add"). On the featured compartment it inverts: white fill with shiso text, 3.25rem tall, "Add to cart". It cycles idle → busy (spinner) → added (check, "Added") → error (danger fill, "Try again"), and the cart count in the header bumps up and turns ume briefly.

### Bento Box (signature)
The lacquer box: lacquer fill, 18px radius, s2–s3 padding and gap, box drop plus a 1px inset lacquer edge. Each compartment is a hue fill with 10px radius, white bold title at the top start, and a round photo cut-in tucked at the bottom end. Linked compartments lift 2px on hover while the photo scales 1.06 and turns −2°. The featured compartment is always shiso, spans 2×2, and holds a full snack: photo, name, prefecture kanji and diet in text, price and the inverted add-to-cart. Prefecture compartments hold a 2rem kanji above the prefecture name.

### Product Card
No container: a square photo with a 12px radius on Warm Tray, the name in bold (two lines max), a label-size facts line (prefecture kanji in bold, then the prefecture name and diets separated by middots), then price and add-to-cart on one row pinned to the bottom. The photo zooms 1.04 on hover; the name turns ume.

### Inputs / Fields
- **Style:** 1px hairline, 10px radius, field background, at least 2.875rem tall, bold 0.9375rem label above.
- **Focus:** border turns ume with a 3px Ume Soft halo.
- **Error / Disabled:** danger border and a label-size danger message; disabled fills with Warm Tray.
- **Search:** a pill with a hairline border, search icon, and an inked pill submit button that turns ume on hover; focus turns the border ume.

### Navigation
A sticky light header: wordmark "Oyatsu." (bold, 1.5rem, ume dot), text nav links in Steeped Ink at medium weight that darken to ink on hover or when current, then round 2.75rem tools (search, language, theme, account, cart). Below 64rem the nav moves to a scrolling sub-row under the bar and the tool labels hide. Filters and admin tabs mark the current item with a 2px ume underline, not a pill.

### Cart Line
A grid row on hairlines: square 10px-radius thumbnail, bold name with a label-size meta line, a round quantity stepper inside a hairline pill, a tabular line total, and a quiet remove link that turns danger on hover.

## Do's and Don'ts

### Do:
- **Do** keep the ground rice paper and let the lacquer box be the only dark, saturated object in a section.
- **Do** fill every bento compartment with something: a photo cut-in, a kanji, or a buyable snack.
- **Do** give each aisle its one hue from the category map and use it for that aisle's compartment, swatch and add-to-cart buttons.
- **Do** keep the featured-snack compartment shiso.
- **Do** write prefecture and diet as plain text on cards and in compartments.
- **Do** show prices with two decimals in tabular figures.
- **Do** use logical properties for every layout value and flip directional icons in RTL.
- **Do** set Arabic headings, wordmark and display text at 0 letter-spacing.

### Don't:
- **Don't** use yellow anywhere in the palette.
- **Don't** put grey or coloured bars behind the header, footer or section heads; separate them with a 1px hairline.
- **Don't** use a heavy or decorative display font; display-size lines stay at 500 apart from the one picked-out phrase.
- **Don't** highlight headline words with a marker, swash or background block.
- **Don't** add badges or chips for diet, prefecture, sale or status; keep them minimal and textual.
- **Don't** show product counts on the storefront.
- **Don't** give an element both a 1px border and a shadow.
- **Don't** leave an empty colour slab in the bento; a compartment with nothing in it is removed, not shown.
- **Don't** build a hero banner over a card grid; the bento is the opening.
