# 📜 Versecraft — Poetry E-Commerce Website

> A full-featured online store for poetry books, anthologies, and poet collections — built with ASP.NET Core MVC and a violet-themed UI.

---

## 🧾 System Description

**Versecraft** is a web-based poetry e-commerce platform where users can browse and purchase poems, anthologies, and curated poet collections. The platform features a customer-facing storefront with search and filtering, a full shopping cart and checkout flow, order tracking, and a complete admin panel for managing products, orders, and users.

The system is divided into two distinct areas:

- **Public Storefront** — Browse, search, and purchase poetry products with an account.
- **Admin Panel** — A separate dashboard for administrators to manage the store.

---

## 🔐 Login Credentials

| Role  | Email                  | Password    | Access                          |
|-------|------------------------|-------------|---------------------------------|
| Admin | admin@versecraft.com   | Admin@1234! | Admin dashboard at `/Admin/Dashboard` |
| User  | Register a new account | Your choice | Customer storefront             |

> The admin account is **auto-created** when you run `Update-Database` — no manual setup needed.

**Password Requirements (for new accounts):**
- Minimum 6 characters
- At least 1 uppercase letter
- At least 1 digit
- At least 1 non-alphanumeric character (e.g. `!`, `@`, `#`)

---

## ⚙️ Tech Stack

| Layer              | Technology                                      |
|--------------------|-------------------------------------------------|
| Framework          | ASP.NET Core MVC (.NET 10)                      |
| ORM                | Entity Framework Core 9                         |
| Database           | SQLite (via `Microsoft.EntityFrameworkCore.Sqlite`) |
| Authentication     | ASP.NET Core Identity                           |
| UI                 | Razor Views (`.cshtml`) + custom CSS            |
| Styling            | Custom violet-themed CSS (`site.css`, `admin.css`) |
| Client-side JS     | Vanilla JS (`site.js`) — dropdown & toast logic |
| IDE                | Visual Studio 2022                              |
| Package Manager    | NuGet                                           |

**NuGet Packages:**
- `Microsoft.AspNetCore.Identity.EntityFrameworkCore` v9.0.4
- `Microsoft.EntityFrameworkCore.Sqlite` v9.0.4
- `Microsoft.EntityFrameworkCore.Tools` v9.0.4
- `Microsoft.AspNetCore.Identity.UI` v9.0.4
- `Microsoft.VisualStudio.Web.CodeGeneration.Design` v9.0.0

---

## 🚀 How to Run

### Requirements
- Visual Studio 2022 (any edition)
- .NET 10 SDK
- SQLite (bundled — no separate install needed)

### Steps

**1. Open the solution**
Double-click `Versecraft.sln` to open in Visual Studio 2022.

**2. Apply the database migration**
Open **Package Manager Console** (Tools → NuGet Package Manager → Package Manager Console) and run:
```
Update-Database
```
This creates the SQLite database, seeds 10 poetry products, and creates the admin account automatically.

**3. Run the project**
Press **F5** or click the green ▶ button. The browser will open at `https://localhost:XXXX`.

---

## 🔄 System Flow

### 👤 User Flow

```
[Landing Page / Home]
        │
        ├── Not logged in → Browse products (read-only)
        │
        └── Login / Register
                │
                ├── REGISTER
                │     └── Enter username, email, password
                │           └── Auto-assigned "User" role → Redirected to Home
                │
                └── LOGIN
                      └── Enter email + password
                            ├── Admin? → Redirected to Admin Dashboard
                            └── User?  → Redirected to Home (storefront)
```

```
[Storefront - Home]
        │
        ├── Search by title or author name
        ├── Filter by type: All / Poem / Anthology / Poet
        │
        └── Browse product listings
                │
                └── Add to Cart
                        │
                        └── [Cart Page]
                                │
                                ├── View items, quantities, subtotal
                                ├── Remove items
                                │
                                └── Proceed to Checkout
                                        │
                                        └── [Checkout Page]
                                                │
                                                ├── Enter delivery address
                                                ├── Select payment method
                                                ├── See estimated delivery date & time window
                                                │
                                                └── Place Order
                                                        │
                                                        └── [Order Confirmation Page]
                                                                └── Shows order number & delivery schedule
```

```
[My Orders]
        │
        └── Lists all past orders
                └── Each order shows:
                        ├── Order number & date
                        ├── Items ordered
                        ├── Total amount
                        └── Progress tracking bar (status: Pending → Processing → Shipped → Delivered)
```

```
[My Profile]
        │
        ├── Edit username, email, full name, bio
        ├── Upload profile photo
        └── Change password
```

```
[Forgot Password Flow]
        │
        └── Enter email
                └── Token-based reset link generated
                        └── In dev mode: reset link shown via TempData
                                └── Enter new password → Confirmation page
```

---

### 🔑 Admin Flow

```
[Admin Login]
        │
        └── Use admin@versecraft.com / Admin@1234!
                └── Redirected to /Admin/Dashboard
```

```
[Admin Dashboard]
        │
        ├── Stats overview: total products, orders, revenue, users
        │
        ├── [Products Management]
        │       ├── View all products
        │       ├── Add new product
        │       │     └── Fields: Title, Type (Poem/Anthology/Poet), Author Name,
        │       │               Author Dates, Description, Price, Photo, Active status
        │       ├── Edit product (including price)
        │       └── Delete product
        │
        ├── [Orders Management]
        │       ├── View all orders from all users
        │       ├── View order details (items, address, payment method)
        │       └── Update order status (Pending / Processing / Shipped / Delivered)
        │
        └── [Users Management]
                └── View all registered users and their details
```

---

## 📦 Product Catalog (Seeded Data)

The database is pre-loaded with 10 products on first run:

| # | Title | Author | Type | Price |
|---|-------|--------|------|-------|
| 1 | The Raven | Edgar Allan Poe | Poem | ₱299 |
| 2 | Leaves of Grass | Walt Whitman | Anthology | ₱549 |
| 3 | I Know Why the Caged Bird Sings | Maya Angelou | Poem | ₱349 |
| 4 | Complete Works | Emily Dickinson | Poet | ₱699 |
| 5 | Ode to a Nightingale | John Keats | Poem | ₱249 |
| 6 | The Waste Land | T.S. Eliot | Poem | ₱379 |
| 7 | Sonnets from the Portuguese | Elizabeth Barrett Browning | Anthology | ₱449 |
| 8 | Selected Poems | Pablo Neruda | Poet | ₱589 |
| 9 | The Road Not Taken | Robert Frost | Poem | ₱179 |
| 10 | Ariel | Sylvia Plath | Anthology | ₱499 |

---

## 📁 Folder Structure

```
Versecraft.sln
Versecraft/
├── Areas/
│   └── Admin/
│       ├── Controllers/
│       │   ├── DashboardController.cs     ← Stats overview
│       │   ├── OrdersController.cs        ← View & update orders
│       │   ├── ProductsController.cs      ← CRUD for products
│       │   └── UsersController.cs         ← View registered users
│       └── Views/
│           ├── Dashboard/Index.cshtml
│           ├── Orders/ Index.cshtml, Detail.cshtml
│           ├── Products/ Index.cshtml, Create.cshtml, Edit.cshtml
│           ├── Users/ Index.cshtml
│           └── Shared/_Layout.cshtml      ← Admin dark-theme layout
├── Controllers/
│   ├── AccountController.cs               ← Login, Register, Forgot/Reset Password
│   ├── CartController.cs                  ← Add, Remove, View cart
│   ├── HomeController.cs                  ← Storefront with search & filter
│   ├── OrdersController.cs                ← Checkout, My Orders, Confirmation
│   ├── ProfileController.cs               ← Edit profile, Change password
│   ├── WritersController.cs               ← Writers/poets listing
│   └── AboutController.cs                 ← About page
├── Data/
│   ├── ApplicationDbContext.cs            ← EF Core DbContext + seeded products
│   └── DbSeeder.cs                        ← Seeds roles + admin user on startup
├── Models/
│   ├── ApplicationUser.cs                 ← Extended Identity user (FullName, Bio, Photo)
│   ├── Cart.cs                            ← Cart + CartItem entities
│   ├── Order.cs                           ← Order + OrderItem + status enums
│   └── Product.cs                         ← Product model (Title, Type, Author, Price)
├── Services/
│   ├── CartService.cs                     ← Cart business logic
│   ├── ImageService.cs                    ← Profile/author photo upload & delete
│   └── OrderService.cs                    ← Order placement + delivery date estimate
├── ViewModels/
│   ├── AccountViewModels.cs               ← Login, Register, ForgotPassword, etc.
│   └── StoreViewModels.cs                 ← Product, Cart, Checkout, Order, Admin VMs
├── Views/
│   ├── Account/   Login, Register, ForgotPassword, ResetPassword
│   ├── Cart/      Cart index page
│   ├── Home/      Storefront homepage
│   ├── Orders/    Checkout, Confirmation, My Orders
│   ├── Profile/   Edit profile + change password
│   ├── Writers/   Poets listing + detail page
│   ├── About/     About page
│   └── Shared/    _Layout.cshtml (main layout), _ValidationScriptsPartial.cshtml
├── wwwroot/
│   ├── css/site.css                       ← Violet-themed styles + animations
│   ├── css/admin.css                      ← Admin panel dark theme
│   ├── js/site.js                         ← Dropdown + toast notifications
│   └── images/                            ← Uploaded author & profile photos
├── appsettings.json                       ← SQLite connection string
├── appsettings.Development.json
└── Program.cs                             ← App startup, DI registrations, auto-migration
```

---

## 🗄️ Database Schema (Key Tables)

| Table | Description |
|-------|-------------|
| `AspNetUsers` | Identity users (extended with FullName, Bio, ProfilePhoto, JoinedAt) |
| `AspNetRoles` | Roles: `Admin`, `User` |
| `AspNetUserRoles` | User-to-role assignments |
| `Products` | Poetry products (Title, Type, AuthorName, AuthorDates, Price, IsActive) |
| `Carts` | One cart per user (FK to user) |
| `CartItems` | Items in a cart (FK to Cart + Product) |
| `Orders` | Orders placed by users (OrderNumber unique, delivery info, status) |
| `OrderItems` | Line items per order (FK to Order + Product, stores snapshot price) |

---

## ✨ Features Summary

### Customer Features
- Register with username, email, and password (with live strength meter)
- Login / Logout with "Remember Me" support (14-day cookie)
- Forgot Password → Reset Password via token
- Browse all poetry products with search and type filtering
- Add/remove items from shopping cart
- Checkout with delivery address, payment method, and estimated delivery window
- Order confirmation page with delivery schedule
- My Orders page with progress tracking bar
- Profile management: edit name, bio, email, and upload a profile photo
- Change password from profile page

### Admin Features
- Role-protected admin area (separate layout and routes under `/Admin/`)
- Dashboard with live stats: product count, order count, revenue, user count
- Full product CRUD: create, edit, delete, toggle active status
- View all orders and update their status
- View all registered users

---

## 🛠️ Troubleshooting

| Problem | Solution |
|---------|----------|
| Migration fails | Make sure `Versecraft` is set as the Startup Project, then re-run `Update-Database` |
| Port conflict | Change the port in `Properties/launchSettings.json` |
| Images not showing | Ensure the `wwwroot/images/profiles/` and `wwwroot/images/authors/` folders exist |
| Admin login redirects to home | Confirm the admin role was seeded — check `DbSeeder.cs` ran on startup |

---

## 👥 Roles

| Role  | Assigned By | Access |
|-------|-------------|--------|
| `Admin` | Auto-seeded at startup | Full access to `/Admin/` area |
| `User`  | Auto-assigned on Register | Customer storefront only |
