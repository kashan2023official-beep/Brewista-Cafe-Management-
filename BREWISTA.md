# BREWISTA — Coffee Shop Management System
## Master Project Specification for AI Agent

> **Read this file first.** This is the single source of truth for the entire project.
> Additional detail files are referenced throughout. Read them when you reach the relevant phase.

---

## What You Are Building

A role-based, real-time coffee shop management system called **BREWISTA**.

Three separate browser interfaces share one ASP.NET Core MVC backend and one SQL Server database:

| Interface | Who Uses It | Device |
|-----------|-------------|--------|
| Customer Kiosk | Walk-in customers | Touchscreen desktop |
| Worker Tablet | Baristas / staff | Tablet |
| Admin Dashboard | Shop manager | Desktop monitor |

No interface shares a login with another. The customer screen has no login at all.

---

## Technology Stack — Do Not Deviate

| Layer | Technology |
|-------|------------|
| Backend | C# ASP.NET Core MVC (controllers return both Views AND JSON API endpoints) |
| Database | SQL Server + Entity Framework Core (code-first) |
| Frontend | Razor Views + Tailwind CSS via CDN + Vanilla JavaScript (fetch API) |
| Charts | Chart.js (CDN) — Power BI-styled bar chart, donut chart, KPI cards |
| IDE assumed | The developer is using an AI-first IDE (Antigravity) |

**Do not use React, Vue, Angular, Blazor, or any JS framework.**
**Do not use SignalR.** Use JavaScript `setInterval` polling every 5 seconds for live updates.
**Do not use any paid or external analytics service.** All chart data comes from the local database.

---

## Project Structure

```
BREWISTA/
├── BREWISTA.md                  ← This file
├── DATABASE.md                  ← Schema, seed data, EF Core setup
├── BACKEND.md                   ← Controllers, models, API endpoints, routing
├── INTERFACE_CUSTOMER.md        ← Customer kiosk UI spec
├── INTERFACE_WORKER.md          ← Worker tablet UI spec
├── INTERFACE_ADMIN.md           ← Admin dashboard UI spec
├── STYLING.md                   ← Tailwind CSS design system & component rules
│
├── Controllers/
│   ├── CustomerController.cs
│   ├── WorkerController.cs
│   ├── AdminController.cs
│   └── ApiController.cs         ← All JSON endpoints live here
├── Models/
│   ├── Product.cs
│   ├── Order.cs
│   ├── OrderItem.cs
│   └── ViewModels/              ← ViewModels for each interface
├── Data/
│   └── BrewistaDbContext.cs
├── Views/
│   ├── Customer/
│   │   └── Index.cshtml
│   ├── Worker/
│   │   └── Index.cshtml
│   └── Admin/
│       └── Index.cshtml
└── wwwroot/
    └── (Tailwind CDN only — no local CSS build required)
```

---

## Build Order

Follow this exact sequence. Read the corresponding `.md` file before starting each phase.

### Phase 1 — Database
Read `DATABASE.md`. Create models, DbContext, migrations, and seed data.

### Phase 2 — Backend / API
Read `BACKEND.md`. Build all controllers and API endpoints. Verify with Postman before touching frontend.

### Phase 3 — Customer Interface
Read `INTERFACE_CUSTOMER.md` + `STYLING.md`. Build the customer kiosk view.

### Phase 4 — Worker Interface
Read `INTERFACE_WORKER.md` + `STYLING.md`. Build the worker tablet view.

### Phase 5 — Admin Interface
Read `INTERFACE_ADMIN.md` + `STYLING.md`. Build the admin dashboard with charts.

### Phase 6 — End-to-End Test
Run full flow: customer places order → worker updates status → admin sees it in charts.
Fix any bugs before marking complete.

---

## Core Business Rules

1. An **Order** belongs to one table number. Table numbers are 1–20.
2. An **Order** has one of four statuses: `New` → `Preparing` → `Ready` → `Delivered`.
3. Only workers and admins can change order status.
4. Only admins can add, edit, or deactivate products.
5. Deactivated products do not appear on the customer kiosk.
6. An **OrderItem** links one Order to one Product with a quantity.
7. Cart state lives in browser `sessionStorage` on the customer screen — no server-side session needed.
8. The customer screen never requires login.
9. Worker and Admin screens use simple cookie-based auth (one hardcoded worker account, one hardcoded admin account — no user management UI required for this version).

---

## Hardcoded Credentials (Demo Only)

| Role | Username | Password |
|------|----------|----------|
| Worker | `worker` | `brew123` |
| Admin | `admin` | `admin123` |

Store these in `appsettings.json`. Use ASP.NET Core cookie authentication middleware.

---

## Done Criteria

- [ ] All three interfaces load without errors
- [ ] Customer can browse menu, add items to cart, and submit an order
- [ ] Order appears on worker screen within 5 seconds (polling)
- [ ] Worker can move order through all four statuses
- [ ] Admin can see all orders, manage products, and view analytics charts
- [ ] Charts (bar + donut + KPI row) render with real data from the database
- [ ] No hardcoded data in the frontend — everything comes from API calls
