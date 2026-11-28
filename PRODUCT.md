# Product

<!-- impeccable:product-schema 1 -->

## Platform

web

## Users

- **Shoppers:** curious snackers who want to explore Japanese snacks — by region of origin, flavor, and dietary needs (vegan, vegetarian, gluten-free, allergens) — and buy a few to try. Browsing on phones first, then desktop.
- **Admins:** the store operator managing products, categories and (later) orders.
- **Evaluators:** this is a portfolio demo; recruiters and developers will judge it by browsing it as a shopper and an admin.

## Product Purpose

A demo online store for Japanese snacks that makes discovering unfamiliar products easy and inviting, then lets the shopper add to cart and check out. Success: an evaluator can browse, filter, understand a product, and complete a purchase flow without friction, and the store feels like a real, crafted product.

## Positioning

Discovery-led, not a plain catalog: products are surfaced by where they come from (prefecture), what they taste like, and what diets they fit, using the structured product details. The shopper learns something about each snack, not just its price.

## Operating Context

- Repo name stays `E-CommerceWebApp`. The in-app brand name is **Oyatsu** (おやつ, "snack time") — chosen by Claude as an assumption, changeable.
- Shopper flows: home → browse/search/filter catalog → product details → cart → checkout (checkout and orders are planned, not built yet).
- Admin flows: manage products and categories; order management planned.
- Accounts: email/password via ASP.NET Identity; Google login when configured.

## Capabilities and Constraints

- Stack: ASP.NET Core 8 MVC + Razor views + Razor Pages (Identity area). Server-rendered; no SPA.
- Current schema: one image per product (stored in DB), no `Details` field yet. Planned: multiple images per product and a `Details` field.
- Must support **light and dark themes**, **Arabic / RTL** layouts, and be **mobile-first**.
- Admin screens use the same design system as the storefront.
- Undecided: payment provider (Stripe test mode is optional), wishlist, reviews.

## Brand Commitments

- None binding beyond the theme (Japanese snacks) and the Oyatsu name assumption.
- Must read clearly as a demo project (e.g. a footer note); must not impersonate the store the product data came from.

## Evidence on Hand

- Product data: `C:\Users\Ahmad\Projects\onlineStore Data\productJson2.json` — 399 products with title, description, details (origin prefecture, allergens, diet labels, size), price, category, and 1–12 images each (`Images/`, 1,167 files).
- Categories: Chips & Savory Snacks, Cookies & Biscuits, Gummies & Candies, Sweets & Chocolates, Tea & Coffee.
- Absent, must not be fabricated: customer reviews, testimonials, ratings, sales numbers, shipping promises, press.

## Product Principles

1. Discovery first: help shoppers find and understand unfamiliar snacks (origin, taste, diet) before asking them to buy.
2. Real data only: show what the product data supports; never invent reviews, ratings or claims.
3. Works everywhere: phone-first, RTL-ready, light and dark, accessible.
4. One system: storefront and admin share the same tokens and components.

## Accessibility & Inclusion

- WCAG 2.2 AA contrast and keyboard access in both themes.
- Full RTL support (Arabic), including mirrored layout and bidirectional text.
- Dietary and allergen info must be readable as text, not color alone.
