# 📜 Versecraft — Poetry E-Commerce Website
### ASP.NET Core 8 MVC | Entity Framework Core | SQL Server LocalDB | Identity

---

## ✅ REQUIREMENTS
- Visual Studio 2022 (any edition)
- .NET 8 SDK (included with VS2022)
- SQL Server LocalDB (included with VS2022)

---

## 🚀 HOW TO RUN (3 steps)

### STEP 1 — Open the solution
Double-click **`Versecraft.sln`** to open in Visual Studio 2022.

### STEP 2 — Apply the database migration
Open **Package Manager Console** (Tools → NuGet Package Manager → Package Manager Console) and run:
```
Update-Database
```
This creates the database and seeds 10 products + admin account automatically.

### STEP 3 — Run the project
Press **F5** or click the green ▶ button.  
The browser will open at `https://localhost:XXXX`

---

## 🔐 LOGIN CREDENTIALS

| Role  | Email                    | Password     |
|-------|--------------------------|--------------|
| Admin | admin@versecraft.com     | Admin@1234!  |
| User  | Register a new account   | Your choice  |

---

## 📁 FOLDER STRUCTURE

```
Versecraft.sln
Versecraft/
├── Areas/
│   └── Admin/
│       ├── Controllers/
│       │   ├── DashboardController.cs
│       │   ├── OrdersController.cs
│       │   ├── ProductsController.cs
│       │   └── UsersController.cs
│       └── Views/
│           ├── Dashboard/Index.cshtml
│           ├── Orders/Index.cshtml, Detail.cshtml
│           ├── Products/Index.cshtml, Create.cshtml, Edit.cshtml
│           ├── Users/Index.cshtml
│           └── Shared/_Layout.cshtml
├── Controllers/
│   ├── AccountController.cs   ← Login, Register, Forgot/Reset Password
│   ├── CartController.cs      ← Add, Remove, View cart
│   ├── HomeController.cs      ← Store homepage with search & filter
│   ├── OrdersController.cs    ← Checkout, My Orders, Confirmation
│   └── ProfileController.cs   ← Edit profile, Change password
├── Data/
│   ├── ApplicationDbContext.cs  ← EF Core DbContext + seeded products
│   └── DbSeeder.cs              ← Seeds roles + admin user
├── Models/
│   ├── ApplicationUser.cs   ← Extended Identity user
│   ├── Cart.cs              ← Cart + CartItem
│   ├── Order.cs             ← Order + OrderItem + enums
│   └── Product.cs           ← Product model
├── Services/
│   ├── CartService.cs       ← Cart business logic
│   ├── ImageService.cs      ← Image upload/delete
│   └── OrderService.cs      ← Order placement + delivery estimate
├── ViewModels/
│   ├── AccountViewModels.cs ← Login, Register, Profile, ForgotPassword, etc.
│   └── StoreViewModels.cs   ← Product, Cart, Checkout, Order, Admin VMs
├── Views/
│   ├── Account/  Login, Register, ForgotPassword, ResetPassword, etc.
│   ├── Cart/     Index (cart page)
│   ├── Home/     Index (store homepage)
│   ├── Orders/   Checkout, Confirmation, Index (my orders)
│   ├── Profile/  Index (edit profile + change password)
│   └── Shared/   _Layout.cshtml, _ValidationScriptsPartial.cshtml
├── wwwroot/
│   ├── css/site.css         ← Violet-themed styles + animations
│   ├── css/admin.css        ← Admin panel dark theme
│   ├── js/site.js           ← Dropdown + toast JS
│   └── images/              ← Uploaded author & profile photos
├── appsettings.json         ← Connection string (LocalDB)
└── Program.cs               ← App startup + DI registrations
```

---

## ✨ FEATURES IMPLEMENTED

### User
- ✅ Register (username + email + password with strength meter)
- ✅ Login with email + password
- ✅ Forgot Password → Reset Password (token link shown in dev mode)
- ✅ Profile dropdown → My Profile / My Orders
- ✅ Edit profile (username, email, full name, bio, photo upload)
- ✅ Change password
- ✅ Browse poems & poets with search + filter tabs
- ✅ Add to cart / remove from cart
- ✅ Checkout with delivery address + payment method
- ✅ Delivery date & time window shown at checkout
- ✅ Order confirmation with delivery schedule
- ✅ My Orders with progress tracking bar

### Admin
- ✅ Separate admin login (role-based access)
- ✅ Dashboard with stats (products, orders, revenue, users)
- ✅ Add product (title, type, author, dates, description, price, photo)
- ✅ Edit product (including price changes)
- ✅ Delete product
- ✅ View all orders + update status
- ✅ View all registered users

---

## ⚙️ TROUBLESHOOTING

**LocalDB not found?**
Install "SQL Server Express LocalDB" from VS Installer → Individual components.

**Migration fails?**
Make sure `Versecraft` is set as the startup project, then re-run `Update-Database`.

**Port conflict?**
Change the port in `Properties/launchSettings.json`.
