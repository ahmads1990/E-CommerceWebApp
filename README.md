# Oyatsu (おやつ) — E-CommerceWebApp

**Oyatsu** is a discovery-led online store for authentic Japanese snacks built with **ASP.NET Core 8 MVC**, **Razor Pages (Identity)**, and **Entity Framework Core 8**.

Designed around a custom **Bento Box** design system ([`DESIGN.md`](DESIGN.md)), the storefront organizes Japanese snacks by regional origin (all 47 Japanese prefectures with kanji), dietary needs (Vegan, Vegetarian, Gluten-Free), allergens, and snack aisles — with full **English and Arabic (RTL)** localization and **light/dark theme** support.

---

## Key Features

### Storefront & Discovery
- **Bento Box Home & Catalog**: Browse snacks by aisle, dietary filter, or Japanese prefecture of origin.
- **Search, Filter & Sort**: Combine full-text search, category, prefecture, and diet filters with sorting (`Price: Low to High`, `Price: High to Low`, `Name: A to Z`, `Newest Arrivals`).
- **Product Details & Gallery**: Multi-photo interactive gallery, prefecture kanji badge, dietary and allergen breakdown, package size, live stock status, and related shelves (*More from {Prefecture}* and *More in {Aisle}*).
- **Bilingual & RTL-First**: Complete English (`en`) and Arabic (`ar`) localization (300+ resource strings) using CSS logical properties, Noto Kufi Arabic typography, and mirrored layouts.
- **Light & Dark Themes**: Warm rice-paper ground (`#FAF6EE`) and deep nori dark mode (`#141210`) with zero-flash persistence.

### Cart, Checkout & Orders
- **Asynchronous Cart**: Instant AJAX add-to-cart with live badge counter, quantity steppers, stock clamping, and ownership validation.
- **Checkout & Inventory Deduction**: 2-column Bento checkout flow that validates available stock, snapshots unit prices into `OrderItem` records, decrements `UnitsInStock`, clears the cart, and dispatches an order confirmation email.
- **Customer Order History**: Track order status (`Waiting`, `Confirming`, `Shipping`, `Delivered`, `Cancelled`) and inspect itemized receipts.

### Store Admin & Analytics
- **Admin Overview Dashboard (`/Admin`)**: Net revenue (excluding cancelled orders), order counts by fulfillment stage, inventory health summary, top-selling snacks table, restock alerts for low/out-of-stock products, and recent orders.
- **Product & Gallery Management (`/Products`)**: Create, edit, and delete products with main cover photo, multiple gallery photos, stock quantity, prefecture, size, diets, and allergens.
- **Aisle Management (`/Category`)**: Manage snack aisles and their Bento compartment hues (`ume`, `beni`, `sakura`, `matcha`, `shiso`, `kinako`, `sora`), with cascade-delete protection when products are assigned.
- **Order Fulfillment (`/Orders/Admin`)**: Filter store orders by status and update fulfillment states.

---

## Architecture

```
E-CommerceWebApp/
├── Areas/Identity/       # Customized ASP.NET Core Identity pages (Login, Register, Account Manage)
├── Controllers/          # Thin MVC controllers (Home, Products, Category, Cart, Orders, Admin)
├── Models/               # Domain entities (Product, ProductImage, Category, Prefecture, Diet, Allergen, Cart, Order)
├── Resources/            # SharedResource.ar.resx localization dictionaries
├── Services/             # Business logic services (ProductService, CartService, OrderService, CategoryService, AdminService)
│   └── Repositories/     # EF Core data access (ProductRepo, CartRepo, OrderRepo, CategoryRepo, LookupRepo)
├── ViewModel/            # Strongly-typed view models & DTOs (no entity over-posting)
├── Views/                # Razor views & partials styled with the Bento Box design system
└── wwwroot/              # Static assets (oyatsu.css design tokens & components, site.js)
E-CommerceWebApp.Tests/   # NUnit test suite (61 unit & integration tests on SQLite in-memory)
```

---

## Getting Started

### Option 1: Run with Docker Compose (Recommended)

```bash
docker compose up --build
```

- Opens at **`http://localhost:8080`**.
- Automatically provisions SQL Server 2022, applies all EF Core migrations, and seeds reference tables (47 prefectures, diets, allergens), starter aisles/products, demo accounts, and sample orders.

### Option 2: Run Locally with .NET 8 SDK & SQL Server

#### Prerequisites
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- SQL Server (LocalDB, Express, or Developer Edition)

#### 1. Configure Connection String
Set your connection string via User Secrets or `appsettings.json`:

```bash
cd E-CommerceWebApp
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=.;Database=ECommerceWebApp;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=true"
```

#### 2. Apply Migrations & Run
```bash
dotnet ef database update
dotnet run
```
*(Migrations and demo accounts are also applied automatically on startup.)*

---

## Demo Accounts

Both accounts are seeded automatically on startup and displayed on the Login page:

| Role | Email | Password | Capabilities |
| :--- | :--- | :--- | :--- |
| **Store Admin** | `admin@managment.com` | `AdminPassword99*` | Full storefront + Admin Dashboard (`/Admin`), Products, Aisles, and Orders management |
| **Shopper** | `shopper@oyatsu.jp` | `ShopperPassword99*` | Browse, cart, checkout, and pre-populated order history (`/Orders`) |

---

## Running Tests

The test suite uses **NUnit** and **EF Core SQLite In-Memory** to test repository queries, sorting, prefecture/diet filtering, cart bounds, stock enforcement, order placement, price snapshotting, and admin dashboard aggregations:

```bash
dotnet test
```

All **61/61 tests** run in ~1 second without requiring an external SQL Server instance.
