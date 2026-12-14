# YumBlazor

YumBlazor is a small online bakery and food-ordering web app built with **Blazor (.NET 10)**.
Customers browse the menu, add items to a cart and pay through **Stripe Checkout**.
Admins manage categories and products and move orders through their lifecycle.

It is a pet project, so it ships with a ready-to-use SQLite database (sample categories, products and two accounts).

---

## Features

**For customers**
- Browse the product menu on the home page, filter by category and search by name.
- Add products to a shopping cart and change quantities.
- Check out with Stripe (test mode) and get an order confirmation page.
- See your own order history and order details.
- Register / log in with email and password (ASP.NET Core Identity), with optional Facebook login.

**For admins**
- Create, edit and delete **categories**.
- Create, edit and delete **products** (name, price, category, special tag, image upload, rich-text description via Radzen HTML editor).
- See **all orders** in a filterable Radzen data grid.
- Change order status: `Approved` → `ReadyForPickUp` → `Completed`, or `Cancelled`.

**Order statuses**

| Status | Meaning |
|---|---|
| `Pending` | Order created, payment not finished yet |
| `Approved` | Stripe payment succeeded |
| `ReadyForPickUp` | Admin marked the order as ready |
| `Completed` | Order picked up |
| `Cancelled` | Order cancelled |

---

## Tech stack

| Area | Technology |
|---|---|
| Framework | .NET 10, Blazor Web App (Interactive Server render mode) |
| Auth | ASP.NET Core Identity with roles (`Admin`, `Customer`), Facebook external login |
| Data | Entity Framework Core 10 + SQLite (`YumBlazor/YumBlazor.db`) |
| UI | Bootstrap 5, Bootstrap Icons, Radzen.Blazor (data grid, HTML editor) |
| Payments | Stripe.net (Stripe Checkout, test mode) |

---

## Project structure

```
YumBlazor.slnx
YumBlazor/
├── Components/
│   ├── Account/          # Identity pages (login, register, manage account, ...)
│   ├── Layout/           # MainLayout, NavBar, NavBarAdmin
│   ├── Pages/
│   │   ├── Home.razor            # menu
│   │   ├── Cart_Pages/           # cart + checkout
│   │   ├── Category_Pages/       # admin: categories
│   │   ├── Product_Pages/        # admin: products
│   │   └── Order_Pages/          # order list, details, confirmation
│   └── Shared/           # BsModal (confirmation dialog)
├── Data/                 # EF Core entities, DbContext, migrations
├── Repository/           # repositories for categories, products, cart, orders
├── Services/             # PaymentService (Stripe), SharedStateService (cart badge)
├── Utility/SD.cs         # role and order status constants
├── wwwroot/              # static files, product images
├── appsettings.json
└── YumBlazor.db          # SQLite database with demo data
```

---

## Getting started

### Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- An IDE (JetBrains Rider, Visual Studio 2026 or VS Code), or just the `dotnet` CLI
- Optional: `dotnet-ef` tool, only if you want to change the database schema

```bash
dotnet tool install --global dotnet-ef
```

### Run locally

```bash
git clone https://github.com/OgabekXolmirzayevTR/YumBlazor.git
cd YumBlazor/YumBlazor
dotnet run --launch-profile http
```

Open **http://localhost:5095** (the `https` profile also serves https://localhost:7299).

The SQLite database `YumBlazor.db` is already in the repo with all migrations applied, so no extra setup is needed.

### Database

The connection string lives in `YumBlazor/appsettings.json`:

```json
"ConnectionStrings": {
  "DefaultConnection": "Data source=YumBlazor.db"
}
```

To start from an empty database, delete `YumBlazor.db`, `YumBlazor.db-shm` and `YumBlazor.db-wal`, then run:

```bash
cd YumBlazor
dotnet ef database update
```

To add a migration after changing an entity:

```bash
dotnet ef migrations add <MigrationName> --output-dir Data/Migrations
dotnet ef database update
```

### Stripe (payments)

Stripe runs in **test mode**. The secret key is read from `StripeApiKey` in `appsettings.json`.
To use your own Stripe account, replace it with your own `sk_test_...` key from the Stripe dashboard.

On the Stripe Checkout page use a test card:

| Field | Value |
|---|---|
| Card number | `4242 4242 4242 4242` |
| Expiry | any future date, e.g. `12/34` |
| CVC | any 3 digits, e.g. `123` |
| Name / ZIP | anything |

---

## Accounts and roles

There is **no seeding code** in the project: no `HasData` for users and no startup initializer.
Roles and users only exist because they are already stored in the committed `YumBlazor.db`.

### Demo accounts

The committed `YumBlazor.db` contains two ready-to-use accounts (emails already confirmed):

| Role | Email | Password |
|---|---|---|
| Admin | `ogabekxuz@gmail.com` | `Admin123!` |
| Customer | `ogabek_xolmirzayev@epam.com` | `Customer123!` |

Log in at `/Account/Login`. The admin sees the Category, Product and all-orders pages; the customer sees the menu, cart and their own orders.

> These are demo passwords for a pet project. If you change them in the app, the new hash is saved in your local `YumBlazor.db`.

### Creating your own account

1. Go to **Register** (`/Account/Register`).
2. Pick a role. The **Admin** option is only offered if no admin exists yet, or if you are already logged in as an admin.
   Because the committed database already has an admin, a fresh visitor can only register as **Customer**.
   To get a new admin, log in as the existing admin and register the new user from there, or start from an empty database (see above), where the first registered user can choose Admin.
3. No real email is sent (`IdentityNoOpEmailSender`). After registering, the confirmation page shows a
   **"Click here to confirm your account"** link. Click it, then log in.

The `Admin` and `Customer` roles are created automatically on the first registration if they don't exist.

---

## Pages

| URL | Access | Description |
|---|---|---|
| `/` | everyone | Menu with category filter and search |
| `/cart` | logged in | Shopping cart and checkout |
| `/order/list` | logged in | Your orders (admins see all orders) |
| `/order/details/{id}` | logged in | Order details, status actions for admin |
| `/order/confirmation/{session_id}` | logged in | Stripe success page |
| `/category` | Admin | Category list |
| `/category/create`, `/category/update/{id}` | Admin | Create / edit category |
| `/product` | Admin | Product list |
| `/product/create`, `/product/update/{id}` | Admin | Create / edit product |
| `/Account/Login`, `/Account/Register` | everyone | Identity pages |

---

## Notes

- This is a learning / pet project. The Stripe key is a test key and the Facebook app settings are configured directly in `Program.cs`.
- Product images uploaded by admins are saved under `YumBlazor/wwwroot/images/product/`.
