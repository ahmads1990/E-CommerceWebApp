# 🍱 Oyatsu (おやつ) — Japanese Snack E-Commerce Storefront

<div align="center">

![.NET](https://img.shields.io/badge/.NET-8.0-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![ASP.NET Core MVC](https://img.shields.io/badge/ASP.NET%20Core-MVC%20%2B%20Identity-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![EF Core](https://img.shields.io/badge/EF%20Core-8.0%20%2B%20SQL%20Server-CC2927?style=for-the-badge&logo=microsoft-sql-server&logoColor=white)
![Localization](https://img.shields.io/badge/i18n-EN%20%2F%20AR%20(RTL)-0A7E8C?style=for-the-badge)
![Tests](https://img.shields.io/badge/NUnit%20Tests-61%2F61%20Passing-brightgreen?style=for-the-badge)
![Docker](https://img.shields.io/badge/Docker-Compose%20Ready-2496ED?style=for-the-badge&logo=docker&logoColor=white)

**A discovery-led Japanese snack storefront built with ASP.NET Core 8 MVC, Razor Views, EF Core 8, and a custom Bilingual Bento Box design system**

🌐 **[Live Storefront Demo](https://ecommercemvc.runasp.net/)**

[Overview](#-overview) • [Features](#-features) • [Architecture](#-architecture) • [Tech Stack](#-tech-stack) • [Database](#-database) • [Getting Started](#-getting-started) • [Routes](#-routes--endpoints) • [Testing](#-testing)

<br />

![Oyatsu storefront preview](oyatsu-preview.webp)

</div>

---

## 📖 Overview

**Oyatsu** (*"snack time"*) is a production-deployed Japanese snack e-commerce platform built with **ASP.NET Core 8.0 MVC**, **Razor Pages (Identity)**, and **Entity Framework Core 8**. Instead of a generic product grid, Oyatsu organizes snacks like a lacquer bento box ([`DESIGN.md`](DESIGN.md)), letting shoppers explore treats by **regional origin across all 47 Japanese prefectures** (with kanji), **dietary preferences**, **allergens**, and **snack aisles** — with seamless **English (LTR) / Arabic (RTL)** switching and **light/dark themes**.

🌐 **Live Demo**: [https://ecommercemvc.runasp.net/](https://ecommercemvc.runasp.net/)

### 🎯 Key Highlights

- 🍱 **Custom Bento Box Design System** — Lacquer-grid storefront with color-coded snack aisles (`beni`, `sakura`, `matcha`, `shiso`, `kinako`, `sora`, `ume`) and warm rice-paper light (`#fbf7f0`) / lacquer dark themes persisted before first paint (`oy-theme`).
- 🌍 **Bilingual English & Arabic (RTL)** — Cookie/query culture switcher (`en` / `ar`) powered by `IStringLocalizer<SharedResource>` (`366` localized keys in `SharedResource.ar.resx`), logical CSS properties, `Noto Kufi Arabic` + `Zen Kaku Gothic New`, and preserved Latin numerals & Gregorian dates for prices and forms.
- 🗾 **47 Prefectures, Diets & Allergens** — Code-first `HasData` reference catalog covering all `47` Japanese prefectures (JIS codes, Kanji, and regions), `3` dietary tags (`Vegetarian`, `Vegan`, `Gluten-Free`), and `11` allergen labels.
- 🗄️ **Isolated SQL Server Schema** — All application and Identity tables plus `__EFMigrationsHistory` live in the dedicated `ecommerce` SQL Server schema (`ApplicationDBContext.Schema`).
- 🛒 **Claim-Scoped AJAX Cart & Transactional Checkout** — `UserCartFilter` injects the user's `CartId` claim, enforcing stock limits, unit-price snapshotting into `OrderItem`, stock deduction, and order confirmation emails.
- 📊 **Store Admin & Analytics Dashboard** — Policy-protected (`CanAccessAdmin`) sales analytics, low/out-of-stock restock alerts (`UnitsInStock <= 5`), product & gallery CRUD, aisle management, and order fulfillment tracking.
- 🧪 **Automated Test Coverage** — `61/61` NUnit unit & repository tests passing against EF Core SQLite In-Memory with zero external database dependency.

---

## 📑 Table of Contents

- [Overview](#-overview)
- [Features](#-features)
- [Architecture](#-architecture)
- [Tech Stack](#-tech-stack)
- [Database](#-database)
- [Getting Started](#-getting-started)
  - [Prerequisites](#prerequisites)
  - [Running with Docker Compose (Recommended)](#running-with-docker-compose-recommended)
  - [Local CLI Development](#local-cli-development)
  - [Default Demo Credentials](#-default-demo-credentials)
- [Routes & Endpoints](#-routes--endpoints)
- [Configuration](#-configuration)
- [Project Structure](#-project-structure)
- [Testing](#-testing)
- [Portfolio Notice](#-portfolio-notice)
- [Author](#-author)

---

## ✨ Features [🔼](#-table-of-contents)

### 🏪 Storefront & Discovery
- **Bento Box Home (`/`)**: Lacquer-grid landing page featuring a spotlight snack, color-coded snack aisles ordered by inventory count, dietary compartments, and top active Japanese prefectures with kanji.
- **Multi-Filter Catalog (`/Products/DisplayProducts`)**: Combine keyword search, snack aisle (`categoryId`), regional origin (`prefectureId`), and diet (`dietId`) filters with sorting (`Featured`, `Price: Low to High`, `Price: High to Low`, `Name: A to Z`, `Newest Arrivals`) and server-side pagination.
- **Product Details & Gallery (`/Products/Details`)**: Cover photo + interactive multi-image gallery switcher (`ProductImage`), prefecture kanji link, diet & allergen badges, package size, live stock indicator (`In stock`, `Only N left in stock`, `Out of stock`), and related shelves (*More from Prefecture* and *More in Aisle*).
- **Bilingual EN / AR & Theme Toggle**: Instant `POST /Home/SetLanguage` cookie switch (`en` ↔ `ar`) with full RTL Bootstrap & custom CSS support, plus `localStorage`-backed light/dark mode toggle.

### 🛒 Shopping Cart, Checkout & Orders
- **Asynchronous AJAX Cart (`/Cart`)**: Claim-scoped cart (`CustomClaims.CartId` via `UserCartFilter`), one-click AJAX add-to-cart (`POST /Cart/UpdateCartItem`) updating the live header badge, quantity steppers clamped to available stock (`Math.Min(99, UnitsInStock)`), and item removal.
- **Checkout & Inventory Deduction (`/Orders/Checkout`)**: Two-column Bento checkout validating live stock, snapshotting `SinglePrice` into `OrderItem`, decrementing `UnitsInStock`, clearing the cart, and sending order confirmation emails via SMTP (`IEmailSender`).
- **Customer Order History (`/Orders`)**: Track order lifecycle status (`Waiting`, `Confirming`, `Shipping`, `Delayed`, `Cancelled`, `Delivered`) and view itemized order receipts (`/Orders/Details/{id}` and `/Orders/Confirmation/{id}`).

### 📊 Store Admin & Analytics
Protected by the `CanAccessAdmin` authorization policy (`CustomClaims.IsAdmin`):
- **Admin Overview Dashboard (`/Admin`)**: Net sales summary (excluding cancelled orders), order counts by status, inventory health summary, top-5 selling snacks table, low/out-of-stock restock alerts (`UnitsInStock <= 5`), and recent orders.
- **Product & Gallery Management (`/Products`)**: Full CRUD for products with cover photo and multi-image gallery uploads (PNG/JPG up to `2 MB` stored in SQL Server), stock levels, prefecture, size, diets, and allergens.
- **Aisle Management (`/Category`)**: Create, edit, and color-code snack aisles (`beni`, `sakura`, `matcha`, `shiso`, `kinako`, `sora`, `ume`) with delete protection when products are assigned.
- **Order Fulfillment (`/Orders/Admin`)**: Filter store orders by `OrderStatus` and advance fulfillment status (`POST /Orders/UpdateStatus`).

### 🔐 Identity & Authentication
- **ASP.NET Core Identity**: Email/password registration, login, email confirmation, and profile management (`Areas/Identity/Pages/Account`), enriched with `CartId` and `IsAdmin` claims.
- **Optional Google OAuth**: Automatically enabled when `Authentication:Google:ClientId` is configured, integrating `Google.Apis.PeopleService.v1` for optional birthday and gender claims.

---

## 🏗️ Architecture [🔼](#-table-of-contents)

The application follows a clean three-tier separation inside the MVC solution — isolating HTTP/Razor presentation, service-layer business rules, and EF Core data access behind interfaces:

```
┌────────────────────────────────────────────────────────────────────┐
│                       Presentation Layer                           │
│   Controllers (Home, Products, Category, Cart, Orders, Admin)      │
│   Razor Views & Partials • Identity Pages • UserCartFilter         │
│   Authorization Policies (CanAccessAdmin) • SharedResource (i18n)  │
└─────────────────────────────────┬──────────────────────────────────┘
                                  │ calls
┌─────────────────────────────────▼──────────────────────────────────┐
│                     Application / Service Layer                    │
│   ProductService • CategoryService • CartService • OrderService    │
│   AdminService • ImageService • EmailSender • PaginationHelper     │
│   Strongly-Typed ViewModels & Filters (No Entity Over-Posting)     │
└─────────────────────────────────┬──────────────────────────────────┘
                                  │ depends on
┌─────────────────────────────────▼──────────────────────────────────┐
│                    Data Access & Domain Layer                      │
│   Repositories (ProductRepo, CategoryRepo, CartRepo, OrderRepo,    │
│   LookupRepo) • ApplicationDBContext (Schema: "ecommerce")         │
│   EF Core Migrations • ReferenceDataSeed • AddDefaultSeedData      │
└────────────────────────────────────────────────────────────────────┘
```

| Layer | Responsibility | Key Components |
| :--- | :--- | :--- |
| **Presentation** | Routing, model validation, localization, authorization, Razor rendering | `Controllers/`, `Views/`, `Areas/Identity/`, `Filters/`, `Authorization/` |
| **Application** | Business rules, checkout transactions, dashboard metrics, image validation, email | `Services/` (`*Service.cs`), `Services/Interfaces/`, `ViewModel/` |
| **Data Access** | Entity modeling, isolated `ecommerce` schema, repositories, reference & demo seeding | `Models/`, `Services/Repositories/`, `ApplicationDBContext.cs`, `Migrations/` |

---

## 💻 Tech Stack [🔼](#-table-of-contents)

| Technology | Version | Purpose |
| :--- | :--- | :--- |
| **.NET / ASP.NET Core MVC** | `8.0` | Server-rendered MVC web framework & Razor Pages (Identity UI) |
| **C#** | `12` | Strongly-typed application & domain logic |
| **Entity Framework Core** | `8.0.32` | Code-first ORM, migrations, and `HasData` reference seeding |
| **Microsoft SQL Server** | `2022` | Primary relational database using isolated `ecommerce` schema |
| **ASP.NET Core Identity** | `8.0.32` | Cookie authentication, claims (`IsAdmin`, `CartId`), optional Google OAuth |
| **Frontend Styling & JS** | Custom + Bootstrap 5 | Custom Bento design system (`oyatsu.css`), vanilla JS (`site.js`), Bootstrap LTR/RTL |
| **Localization** | `IStringLocalizer` | Bilingual English (`en`, LTR) & Arabic (`ar`, RTL) via `SharedResource.ar.resx` (`366` keys) |
| **Testing** | `NUnit 3.14` | `61` automated unit & repository tests on EF Core SQLite In-Memory |
| **Docker & Compose** | Latest | Multi-stage `.NET 8` runtime container + `SQL Server 2022` orchestration |

---

## 🗄️ Database [🔼](#-table-of-contents)

All tables and the migration history table (`ecommerce.__EFMigrationsHistory`) are isolated under the **`ecommerce`** SQL Server schema via `ApplicationDBContext`:

```mermaid
erDiagram
    ApplicationUser {
        string Id PK
        string FirstName
        string LastName
        string Email
        datetime BirthDate
        bool GenderIsMale
    }
    Cart {
        int Id PK
        string UserId FK
        datetime TimeCreated
    }
    CartItem {
        int ID PK
        int CartID FK
        int ProductID FK
        int Amount
        decimal SinglePrice
    }
    Order {
        int OrderId PK
        string UserId FK
        int OrderStatus
        datetime TimeCreated
        datetime TimeConfirmed
    }
    OrderItem {
        int OrderItemId PK
        int OrderId FK
        int ProductID FK
        int Amount
        decimal SinglePrice
    }
    Category {
        int CategoryID PK
        string CategoryName
        string Color
    }
    Prefecture {
        int PrefectureID PK
        string Name
        string Kanji
        string Region
    }
    Product {
        int ProductID PK
        int CategoryId FK
        int PrefectureId FK
        int ProductImageID FK
        string ProductName
        decimal Price
        int UnitsInStock
        string Size
    }
    ProductImage {
        int ProductImageID PK
        int ProductID FK
        bytes ImageData
        int SortOrder
        datetime CreatedAt
    }
    Diet {
        int DietID PK
        string Name
    }
    Allergen {
        int AllergenID PK
        string Name
    }

    ApplicationUser ||--o| Cart : owns
    Cart ||--o{ CartItem : contains
    Product ||--o{ CartItem : referenced_in
    ApplicationUser ||--o{ Order : places
    Order ||--o{ OrderItem : contains
    Product ||--o{ OrderItem : ordered_as
    Category ||--o{ Product : groups
    Prefecture ||--o{ Product : originates
    Product ||--o{ ProductImage : has_gallery
    Product }o--o{ Diet : ProductDiets
    Product }o--o{ Allergen : ProductAllergens
```

### Order Fulfillment Lifecycle

```
Waiting ──▶ Confirming ──▶ Shipping ──▶ Delivered
                  │            │
                  └──▶ Delayed ┴──▶ Cancelled
```

---

## 🚀 Getting Started [🔼](#-table-of-contents)

### Prerequisites

| Tool | Version | Notes |
| :--- | :--- | :--- |
| **[.NET SDK](https://dotnet.microsoft.com/download/dotnet/8.0)** | `8.0` | Required for local CLI build, run, and tests |
| **[Docker Desktop](https://www.docker.com/products/docker-desktop/)** | Latest | *(Recommended)* Spins up the web app and SQL Server 2022 together |
| **SQL Server** | `2022` / LocalDB / Express | Required only for non-Docker local runs |

---

### Running with Docker Compose (Recommended)

Launch the web storefront and SQL Server 2022 stack with a single command:

```bash
git clone https://github.com/ahmads1990/E-CommerceWebApp.git
cd E-CommerceWebApp
docker compose up --build
```

- Browse the storefront at **`http://localhost:8080`**.
- Automatically starts **SQL Server 2022** (`oyatsu-db`), waits for the database health check, applies all EF Core migrations in the `ecommerce` schema, and seeds `47` prefectures, `3` diets, `11` allergens, starter aisles/products, demo accounts, and sample orders.

---

### Local CLI Development

1. **Clone the Repository**:
   ```bash
   git clone https://github.com/ahmads1990/E-CommerceWebApp.git
   cd E-CommerceWebApp
   ```

2. **Configure Connection String via User Secrets**:
   ```bash
   cd E-CommerceWebApp
   dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=localhost;Database=ECommerceWebApp;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=true"
   ```

3. **Apply Migrations & Run**:
   ```bash
   dotnet ef database update
   dotnet run
   ```

4. **Open Storefront**:
   Navigate to **`https://localhost:7110`** (or **`http://localhost:5295`**). Startup automatically verifies migrations and seeds initial demo data via `AddDefaultSeedData`.

---

### 🔑 Default Demo Credentials

Both accounts are seeded automatically on startup by `AddDefaultSeedData.cs` and displayed on `/Identity/Account/Login`:

| Role | Email | Password | Access |
| :--- | :--- | :--- | :--- |
| **Store Admin** | `admin@managment.com` | `AdminPassword99*` | Full storefront + Admin Dashboard (`/Admin`), Products, Aisles, and Orders management |
| **Shopper** | `shopper@oyatsu.jp` | `ShopperPassword99*` | Storefront browsing, AJAX cart, checkout, and pre-populated order history (`/Orders`) |

---

## 🧭 Routes & Endpoints [🔼](#-table-of-contents)

> **Auth Legend:** 🔓 Public · 🔐 Authenticated User (`CartId` claim) · 🛡️ Store Admin (`CanAccessAdmin` policy)

```mermaid
mindmap
  root((Oyatsu MVC))
    Home
      GET /
      POST /Home/SetLanguage
      GET /Home/Privacy
      GET /Home/Status/code
    Products
      GET /Products/DisplayProducts
      GET /Products/Details
      GET /Products/Image/id
      GET /Products/GalleryImage/id
      GET /Products/Index
      GET/POST /Products/Create
      GET/POST /Products/Update
      POST /Products/Delete
    Category
      GET /Category/Index
      GET/POST /Category/Create
      GET/POST /Category/Update
      POST /Category/Delete
    Cart
      GET /Cart/Index
      POST /Cart/UpdateCartItem
      POST /Cart/UpdateCartItemAmount
      POST /Cart/RemoveCartItem
    Orders
      GET /Orders/Index
      GET /Orders/Details/id
      GET/POST /Orders/Checkout
      GET /Orders/Confirmation/id
      GET /Orders/Admin
      POST /Orders/UpdateStatus
    Admin
      GET /Admin/Index
```

### Storefront & Catalog (`HomeController`, `ProductsController`)
| Method | Route | Auth | Description |
| :--- | :--- | :--- | :--- |
| `GET` | `/` | 🔓 | Bento Box home page (featured snack, aisles, diets, top prefectures) |
| `POST` | `/Home/SetLanguage` | 🔓 | Persist `en` or `ar` UI culture in cookie and redirect back |
| `GET` | `/Home/Status/{code}` | 🔓 | Styled 404 / 403 status code pages |
| `GET` | `/Products/DisplayProducts` | 🔓 | Search, filter (`categoryId`, `prefectureId`, `dietId`), sort, and paginate catalog |
| `GET` | `/Products/Details?productID={id}` | 🔓 | Product detail page, gallery, nutrition/allergen specs, and related shelves |
| `GET` | `/Products/Image/{id}` | 🔓 | Cached (`86400s`) cover image binary stream |
| `GET` | `/Products/GalleryImage/{id}` | 🔓 | Cached (`86400s`) gallery image binary stream |

### Shopping Cart & Orders (`CartController`, `OrdersController`)
| Method | Route | Auth | Description |
| :--- | :--- | :--- | :--- |
| `GET` | `/Cart` | 🔐 | View claim-scoped shopping cart |
| `POST` | `/Cart/UpdateCartItem` | 🔐 | AJAX add-to-cart returning `{ success, cartCount }` |
| `POST` | `/Cart/UpdateCartItemAmount` | 🔐 | Update line-item quantity (clamped to stock) |
| `POST` | `/Cart/RemoveCartItem` | 🔐 | Remove item from cart |
| `GET` | `/Orders` | 🔐 | Customer order history |
| `GET` | `/Orders/Details/{id}` | 🔐 | Itemized order receipt |
| `GET` / `POST` | `/Orders/Checkout` | 🔐 | Validate stock, place order, snapshot prices, deduct stock, clear cart |
| `GET` | `/Orders/Confirmation/{id}` | 🔐 | Post-checkout confirmation page |

### Store Administration (`AdminController`, `ProductsController`, `CategoryController`, `OrdersController`)
| Method | Route | Auth | Description |
| :--- | :--- | :--- | :--- |
| `GET` | `/Admin` | 🛡️ | Store analytics, order status summary, top-5 products, low-stock alerts |
| `GET` | `/Products` | 🛡️ | Paginated admin product inventory table |
| `GET` / `POST` | `/Products/Create` | 🛡️ | Create snack with cover photo & gallery upload |
| `GET` / `POST` | `/Products/Update/{productID}` | 🛡️ | Edit snack details, stock, diets, allergens, and images |
| `POST` | `/Products/Delete/{productID}` | 🛡️ | Delete product |
| `GET` | `/Category` | 🛡️ | Manage snack aisles & Bento compartment hues |
| `GET` / `POST` | `/Category/Create` / `Update` | 🛡️ | Create or edit snack aisle |
| `POST` | `/Category/Delete/{id}` | 🛡️ | Delete aisle (blocked if products are assigned) |
| `GET` | `/Orders/Admin` | 🛡️ | Filter and inspect all customer orders by status |
| `POST` | `/Orders/UpdateStatus` | 🛡️ | Update fulfillment `OrderStatus` |

---

## ⚙️ Configuration [🔼](#-table-of-contents)

Store sensitive keys in **.NET User Secrets** or environment variables rather than committing credentials to source control. Expected configuration structure:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=ECommerceWebApp;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=true"
  },
  "EmailServerSettings": {
    "Host": "smtp.example.com",
    "Port": 587,
    "SenderEmail": "noreply@oyatsu.example",
    "SenderName": "Oyatsu Store",
    "Username": "your-smtp-username",
    "Password": "your-smtp-password"
  },
  "Authentication": {
    "Google": {
      "ClientId": "your-google-oauth-client-id",
      "ClientSecret": "your-google-oauth-client-secret"
    }
  }
}
```

> 💡 **Note:** `Authentication:Google` is optional — if `ClientId` is omitted, Google OAuth registration is skipped automatically. SMTP settings are used for account confirmation and order confirmation emails.

---

## 📂 Project Structure [🔼](#-table-of-contents)

```text
E-CommerceWebApp/
├── oyatsu-preview.webp                  # Storefront preview screenshot
├── DESIGN.md                            # Lacquer Bento design system tokens & rules
├── Dockerfile                           # Multi-stage .NET 8 SDK build & ASP.NET runtime
├── docker-compose.yml                   # Web app + SQL Server 2022 local stack
├── E-CommerceWebApp.sln                 # Visual Studio / .NET solution
│
├── E-CommerceWebApp/                    # Main ASP.NET Core 8 MVC Application
│   ├── Areas/Identity/                  # Customized ASP.NET Core Identity Razor Pages
│   ├── Authorization/                   # CustomClaims (IsAdmin, CartId) & CustomPolicies
│   ├── Controllers/                     # Home, Products, Category, Cart, Orders, Admin (6 controllers)
│   ├── Filters/                         # UserCartFilter (injects CartId claim into actions)
│   ├── Migrations/                      # EF Core schema & reference data migrations
│   ├── Models/                          # Product, ProductImage, Category, Prefecture, Diet, Allergen, Cart, Order
│   ├── Properties/                      # launchSettings.json (ports 7110 / 5295)
│   ├── Resources/                       # SharedResource.ar.resx (366 Arabic localization strings)
│   ├── Services/                        # Business services, ImageService, EmailSender, Seeders
│   │   ├── Interfaces/                  # IProductService, ICategoryService, ICartService, IOrderService, IAdminService
│   │   └── Repositories/                # ProductRepo, CategoryRepo, CartRepo, OrderRepo, LookupRepo
│   ├── ViewModel/                       # Strongly-typed view models & ProductFilter
│   ├── Views/                           # Razor views & partials (Storefront, Checkout, Orders, Admin)
│   ├── wwwroot/                         # oyatsu.css, site.js, Bootstrap LTR/RTL assets
│   └── Program.cs                       # DI container, localization, schema config & middleware pipeline
│
└── E-CommerceWebApp.Tests/              # NUnit Automated Test Suite (61 tests)
    ├── AdminServiceTests.cs
    ├── CartTests.cs
    ├── CategoryRepoTests.cs
    ├── CategoryServiceTests.cs
    ├── OrderRepoTests.cs
    ├── OrderServiceTests.cs
    ├── PaginationHelperTests.cs
    └── ProductRepoTests.cs
```

---

## 🧪 Testing [🔼](#-table-of-contents)

The test suite uses **NUnit 3.14** and **EF Core SQLite In-Memory** (`E-CommerceWebApp.Tests`) so all tests run deterministically without an external SQL Server instance:

```bash
dotnet test
```

For detailed test output:

```bash
dotnet test --logger "console;verbosity=normal"
```

**61/61 tests passing** across `AdminServiceTests`, `CartTests`, `CategoryRepoTests`, `CategoryServiceTests`, `OrderRepoTests`, `OrderServiceTests`, `PaginationHelperTests`, and `ProductRepoTests`.

---

## 📝 Portfolio Notice

> Oyatsu is a portfolio demonstration project. Product names, descriptions, and sample orders are for illustration only; checkout simulates order placement without collecting real payment details.

---

## 👨‍💻 Author

**Ahmad**  
[![GitHub](https://img.shields.io/badge/GitHub-100000?style=flat&logo=github&logoColor=white)](https://github.com/ahmads1990)

---

<div align="center">

**⭐ Star this repository if you find it helpful!**

Made with ❤️ using ASP.NET Core 8 MVC

</div>
