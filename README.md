# Oyatsu (おやつ) — E-CommerceWebApp

> A discovery-led Japanese snack storefront built with **ASP.NET Core 8 MVC**, **Razor Pages (Identity)**, and **Entity Framework Core 8**, featuring a custom **Bento Box** design system, bilingual **English / Arabic (RTL)** support, **light/dark themes**, AJAX cart, checkout, and an admin analytics & fulfillment dashboard.

![.NET 8](https://img.shields.io/badge/.NET-8.0-512BD4?style=flat-square&logo=dotnet)
![ASP.NET Core MVC](https://img.shields.io/badge/ASP.NET%20Core-MVC%20%2B%20Identity-512BD4?style=flat-square)
![EF Core 8](https://img.shields.io/badge/EF%20Core-8.0%20%2B%20SQL%20Server-CC2927?style=flat-square)
![Tests](https://img.shields.io/badge/NUnit%20Tests-61%2F61%20Passing-2f7a2c?style=flat-square)
![Docker](https://img.shields.io/badge/Docker-Compose%20Ready-2496ED?style=flat-square&logo=docker&logoColor=white)

![Oyatsu storefront preview](oyatsu-preview.webp)

---

## Why Oyatsu

Instead of a generic product grid, **Oyatsu** (*"snack time"*) organizes Japanese snacks like a lacquer bento box ([`DESIGN.md`](DESIGN.md)). Shoppers discover snacks by **regional origin** across all 47 Japanese prefectures (with kanji), **dietary preferences** (Vegan, Vegetarian, Gluten-Free), **allergens**, and **snack aisles** — and can switch seamlessly between **English (LTR)** and **Arabic (RTL)** or **light** (rice-paper) and **dark** (lacquer) themes.

---

## Key Features

### Storefront & Discovery
- **Bento Box Home (`/`)**: Lacquer-grid opening featuring a spotlight snack, color-coded snack aisles, dietary compartments, and top active Japanese prefectures with kanji.
- **Search, Multi-Filter & Sort (`/Products/DisplayProducts`)**: Combine keyword search, aisle (`categoryId`), origin (`prefectureId`), and diet (`dietId`) filters with sorting (`Featured`, `Price: Low to High`, `Price: High to Low`, `Name: A to Z`, `Newest Arrivals`) and server-side pagination.
- **Product Details & Interactive Gallery (`/Products/Details`)**: Cover photo + multi-image gallery switcher, prefecture kanji link, dietary and allergen specifications (47 prefectures, 3 diets, 11 allergens), package size, live stock indicator (`In stock`, `Only N left in stock`, `Out of stock`), and related shelves (*More from {Prefecture}* and *More in {Aisle}*).
- **Bilingual English & Arabic (RTL-First)**: Cookie/query culture toggle (`en` / `ar`) backed by 366 localized strings in `Resources/SharedResource.ar.resx`, CSS logical properties, `Noto Kufi Arabic` + `Zen Kaku Gothic New`, and preserved Latin numerals/Gregorian dates for prices and forms.
- **Light & Dark Themes**: Warm rice-paper light mode (`#fbf7f0`) and dark mode persisted in `localStorage` (`oy-theme`) before first paint to prevent theme flash.

### Shopping Cart, Checkout & Orders
- **Asynchronous Cart (`/Cart`)**: Claim-scoped cart (`CustomClaims.CartId`), instant AJAX add-to-cart with live header badge counter, quantity steppers clamped to `Math.Min(99, UnitsInStock)`, and per-cart ownership checks.
- **Checkout & Inventory Deduction (`/Orders/Checkout`)**: Two-column Bento checkout that validates available stock, snapshots unit prices into `OrderItem` records, decrements `UnitsInStock`, clears the cart, and dispatches an order confirmation email (resilient when SMTP is unconfigured in local dev).
- **Customer Order History (`/Orders`)**: Track fulfillment status (`Waiting`, `Confirming`, `Shipping`, `Delayed`, `Cancelled`, `Delivered`) and inspect itemized order confirmations and receipts (`/Orders/Details/{id}`).

### Store Admin & Analytics
Protected by the `CanAccessAdmin` authorization policy (`CustomClaims.IsAdmin`):
- **Admin Overview Dashboard (`/Admin`)**: Net sales (excluding cancelled orders), order counts by status, inventory health summary, top-5 selling snacks table, low/out-of-stock restock alerts (`UnitsInStock <= 5`), and recent orders.
- **Product & Gallery Management (`/Products`)**: Full CRUD for products with cover photo and multi-image gallery uploads (PNG/JPG up to 2 MB stored in SQL Server), stock levels, prefecture, size, diets, and allergens.
- **Aisle Management (`/Category`)**: Manage snack aisles and their Bento compartment hues (`beni`, `sakura`, `matcha`, `shiso`, `kinako`, `sora`, `ume`) with delete protection when products are assigned.
- **Order Fulfillment (`/Orders/Admin`)**: Filter store orders by `OrderStatus` and update fulfillment progress.

### Authentication
- **ASP.NET Core Identity**: Email/password registration, login, and profile management (`Areas/Identity/Pages/Account`), enriched with `CartId` and `IsAdmin` claims.
- **Optional Google OAuth**: Automatically enabled when `Authentication:Google:ClientId` is configured (with Google People API integration for optional birthday/gender claims).

---

## Tech Stack

| Layer | Technology |
| :--- | :--- |
| **Framework** | ASP.NET Core 8.0 MVC + Razor Pages (Identity UI) |
| **Data Access** | Entity Framework Core 8.0.32 + SQL Server (Migrations & `HasData` reference seed) |
| **Authentication** | ASP.NET Core Identity + Optional Google OAuth (`Google.Apis.PeopleService.v1`) |
| **Frontend** | Server-rendered Razor Views, custom CSS design system (`oyatsu.css`), vanilla JS (`site.js`), Bootstrap 5 (LTR/RTL) + Bootstrap Icons |
| **Localization** | `IStringLocalizer<SharedResource>` (`en` default + `ar` RTL `.resx`) |
| **Testing** | NUnit 3.14 + EF Core SQLite In-Memory (`E-CommerceWebApp.Tests`) |
| **Containers** | Multi-stage `Dockerfile` + `docker-compose.yml` (`.NET 8` + `SQL Server 2022`) |

---

## Project Structure

```text
E-CommerceWebApp/
├── oyatsu-preview.webp            # Storefront screenshot for documentation
├── DESIGN.md                      # Lacquer Bento design system tokens & rules
├── Dockerfile                     # Multi-stage .NET 8 SDK build & ASP.NET runtime
├── docker-compose.yml             # Web app + SQL Server 2022 local stack
├── E-CommerceWebApp.sln
├── E-CommerceWebApp/
│   ├── Areas/Identity/            # Customized ASP.NET Core Identity pages
│   ├── Authorization/             # CustomClaims (IsAdmin, CartId) & CustomPolicies
│   ├── Controllers/               # Home, Products, Category, Cart, Orders, Admin
│   ├── Filters/                   # UserCartFilter (injects CartId claim into actions)
│   ├── Migrations/                # EF Core schema & reference data migrations
│   ├── Models/                    # Product, ProductImage, Category, Prefecture, Diet, Allergen, Cart, Order
│   ├── Resources/                 # SharedResource.ar.resx (366 Arabic UI strings)
│   ├── Services/                  # ProductService, CartService, OrderService, CategoryService, AdminService,
│   │   │                          # ImageService, EmailSender, AddDefaultSeedData, ReferenceDataSeed
│   │   └── Repositories/          # ProductRepo, CartRepo, OrderRepo, CategoryRepo, LookupRepo
│   ├── ViewModel/                 # Strongly-typed view models & filters (no entity over-posting)
│   ├── Views/                     # Razor views & partials (Storefront, Checkout, Orders, Admin)
│   └── wwwroot/                   # oyatsu.css, site.js, Bootstrap LTR/RTL libraries
└── E-CommerceWebApp.Tests/        # 61 NUnit tests on EF Core SQLite In-Memory
```

---

## Getting Started

### Option 1: Docker Compose (Recommended)

Prerequisites: [Docker Desktop](https://www.docker.com/products/docker-desktop/) (or Docker Engine + Compose plugin).

```bash
docker compose up --build
```

- Browse the storefront at **`http://localhost:8080`**.
- Automatically starts **SQL Server 2022** (`oyatsu-db`), waits for health check, applies all EF Core migrations, and seeds reference tables (47 prefectures, 3 diets, 11 allergens), starter aisles/products, demo accounts, and sample orders.

### Option 2: Run Locally with .NET 8 SDK & SQL Server

#### Prerequisites
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- SQL Server (LocalDB, Express, or Developer Edition)

#### 1. Configure Connection String (and Optional Integrations)

Set your SQL Server connection string via User Secrets:

```bash
cd E-CommerceWebApp
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=.;Database=ECommerceWebApp;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=true"
```

Optional configuration keys (via User Secrets or environment variables):
- **SMTP Email** (`EmailServerSettings:Host`, `Port`, `SenderEmail`, `SenderName`, `Username`, `Password`) — used for account confirmation and order confirmation emails.
- **Google Login** (`Authentication:Google:ClientId`, `Authentication:Google:ClientSecret`) — skipped automatically if omitted.

#### 2. Apply Migrations & Run

```bash
dotnet ef database update
dotnet run
```

The app launches at **`https://localhost:7110`** (or `http://localhost:5295`) and runs migrations + demo seeding automatically on startup.

---

## Demo Accounts

Both accounts are seeded automatically on startup and shown on the `/Identity/Account/Login` page:

| Role | Email | Password | Access |
| :--- | :--- | :--- | :--- |
| **Store Admin** | `admin@managment.com` | `AdminPassword99*` | Full storefront + Admin Dashboard (`/Admin`), Products, Aisles, and Orders management |
| **Shopper** | `shopper@oyatsu.jp` | `ShopperPassword99*` | Storefront browsing, cart, checkout, and pre-populated order history (`/Orders`) |

---

## Running Tests

The test suite uses **NUnit** and **EF Core SQLite In-Memory** to verify repository queries, sorting, prefecture/diet filtering, gallery images, cart quantity bounds, stock enforcement, checkout price snapshotting, order management, pagination, and admin dashboard aggregations:

```bash
dotnet test
```

All **61/61 tests** run locally without an external SQL Server instance.

---

## Portfolio Notice

> Oyatsu is a portfolio demonstration project. Product names, descriptions, and sample orders are for illustration only; checkout simulates order placement without collecting real payment details.
