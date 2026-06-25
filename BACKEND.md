# BACKEND.md — Controllers, API Endpoints & Auth

> Read this during **Phase 2** of the build order defined in `BREWISTA.md`.

---

## Architecture Overview

This project uses **ASP.NET Core MVC** with a hybrid approach:
- MVC controllers serve the three Razor View pages (one per interface)
- A dedicated `ApiController` serves all JSON endpoints consumed by JavaScript `fetch()` calls

All frontend data interaction goes through the API controller. The MVC controllers only render the initial HTML shell.

---

## Authentication Setup (Program.cs)

```csharp
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Admin/Login";
        options.AccessDeniedPath = "/Admin/AccessDenied";
        options.ExpireTimeSpan = TimeSpan.FromHours(8);
    });

builder.Services.AddAuthorization();
```

Also add:
```csharp
app.UseAuthentication();
app.UseAuthorization();
```

---

## Hardcoded Credentials

Read from `appsettings.json`:

```json
"Auth": {
  "WorkerUsername": "worker",
  "WorkerPassword": "brew123",
  "AdminUsername": "admin",
  "AdminPassword": "admin123"
}
```

---

## MVC Controllers (View Rendering Only)

### CustomerController.cs
```csharp
[AllowAnonymous]
public class CustomerController : Controller
{
    public IActionResult Index() => View();
}
```
Route: `/Customer` → renders `Views/Customer/Index.cshtml`

### WorkerController.cs
```csharp
[Authorize(Roles = "Worker,Admin")]
public class WorkerController : Controller
{
    public IActionResult Index() => View();
}
```
Route: `/Worker` → renders `Views/Worker/Index.cshtml`

### AdminController.cs
```csharp
[Authorize(Roles = "Admin")]
public class AdminController : Controller
{
    public IActionResult Index() => View();

    [AllowAnonymous]
    [HttpGet]
    public IActionResult Login() => View();

    [AllowAnonymous]
    [HttpPost]
    public async Task<IActionResult> Login(string username, string password, string returnUrl = "/Admin")
    {
        // Check credentials from IConfiguration
        // If admin → sign in with role "Admin"
        // If worker → sign in with role "Worker", redirect to /Worker
        // Else → return Login view with error
    }

    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync();
        return RedirectToAction("Login");
    }
}
```

---

## API Controller — All JSON Endpoints

```csharp
[ApiController]
[Route("api")]
public class ApiController : ControllerBase
{
    private readonly BrewistaDbContext _db;
    public ApiController(BrewistaDbContext db) => _db = db;
    // ... all endpoints below
}
```

### Products

#### GET /api/products
Returns all available products (Available == true).
Used by: Customer kiosk on page load.

Response:
```json
[
  { "id": 1, "name": "Espresso", "category": "Coffee", "price": 2.50, "imageUrl": null }
]
```

#### GET /api/admin/products
Returns ALL products including unavailable ones.
Requires: Admin role.

#### POST /api/admin/products
Creates a new product.
Requires: Admin role.
Body: `{ name, category, price, imageUrl }`

#### PUT /api/admin/products/{id}
Updates a product.
Requires: Admin role.
Body: `{ name, category, price, imageUrl, available }`

#### PATCH /api/admin/products/{id}/toggle
Toggles `Available` between true/false.
Requires: Admin role.

---

### Orders

#### POST /api/orders
Submits a new order from the customer kiosk.
No auth required.

Request body:
```json
{
  "tableNumber": 5,
  "items": [
    { "productId": 1, "quantity": 2 },
    { "productId": 4, "quantity": 1 }
  ]
}
```

Response: `201 Created` with the new order id.

Implementation:
1. Create `Order` with status `"New"` and current UTC time
2. Create `OrderItem` records for each item in the array
3. Save to database
4. Return `{ orderId: newOrder.Id }`

#### GET /api/orders
Returns all orders with status `New` or `Preparing` or `Ready` (active orders).
Used by: Worker tablet (polled every 5 seconds).
Requires: Worker or Admin role.

Response includes nested items with product name and price:
```json
[
  {
    "id": 42,
    "tableNumber": 5,
    "status": "New",
    "createdAt": "2024-01-15T10:30:00Z",
    "items": [
      { "productId": 1, "productName": "Espresso", "quantity": 2, "price": 2.50 }
    ],
    "total": 5.00
  }
]
```

#### PATCH /api/orders/{id}/status
Updates order status.
Requires: Worker or Admin role.
Body: `{ "status": "Preparing" }` — validate it is one of the four valid values.

#### GET /api/admin/orders
Returns ALL orders (including Delivered), most recent first.
Requires: Admin role.
Used by: Admin dashboard live orders panel.

#### DELETE /api/admin/orders/{id}
Cancels (deletes) an order.
Requires: Admin role.

---

### Analytics

#### GET /api/admin/analytics
Returns aggregated data for the admin charts.
Requires: Admin role.

Response shape:
```json
{
  "kpi": {
    "totalOrders": 142,
    "totalRevenue": 587.50,
    "averageOrderValue": 4.14
  },
  "dailySales": [
    { "date": "2024-01-09", "revenue": 120.00 },
    { "date": "2024-01-10", "revenue": 95.50 },
    { "date": "2024-01-11", "revenue": 145.00 },
    { "date": "2024-01-12", "revenue": 88.00 },
    { "date": "2024-01-13", "revenue": 139.00 }
  ],
  "categoryBreakdown": [
    { "category": "Coffee",      "orderCount": 85 },
    { "category": "Tea",         "orderCount": 20 },
    { "category": "Cold Drinks", "orderCount": 22 },
    { "category": "Food",        "orderCount": 10 },
    { "category": "Desserts",    "orderCount": 5 }
  ]
}
```

Implementation notes:
- `dailySales`: Query `Orders` joined with `OrderItems` + `Products`, group by `CreatedAt` date, sum `Price * Quantity` per day. Return last 7 days.
- `categoryBreakdown`: Count `OrderItems` grouped by `Product.Category`.
- `kpi.totalOrders`: Count all orders with status `Delivered`.
- `kpi.totalRevenue`: Sum of all delivered order totals.
- `kpi.averageOrderValue`: totalRevenue / totalOrders (round to 2 decimal places).

---

## ViewModels

Create these in `Models/ViewModels/`:

```csharp
// Used for the POST /api/orders endpoint
public class PlaceOrderRequest
{
    public int TableNumber { get; set; }
    public List<OrderItemRequest> Items { get; set; } = new();
}

public class OrderItemRequest
{
    public int ProductId { get; set; }
    public int Quantity { get; set; }
}

// Used for PATCH /api/orders/{id}/status
public class UpdateStatusRequest
{
    public string Status { get; set; } = string.Empty;
}
```

---

## Default Route

In `Program.cs` set the default route to the customer interface:
```csharp
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Customer}/{action=Index}/{id?}");
```

So navigating to `/` loads the customer kiosk automatically.
