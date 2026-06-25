# INTERFACE_ADMIN.md — Admin Dashboard

> Read this during **Phase 5** alongside `STYLING.md`.
> File: `Views/Admin/Index.cshtml`
> Charts: Chart.js via CDN — Power BI aesthetic

---

## Purpose

Full operational overview for the shop manager. Live orders + product management + analytics — all in one screen.

---

## Layout Structure

```
┌──────────────────────────────────────────────────────────────────┐
│  BREWISTA Admin          [Worker View]  [Logout]                 │
├────────────┬─────────────────────────────────────────────────────┤
│            │                                                      │
│  NAV       │  MAIN CONTENT AREA                                  │
│  ────────  │                                                      │
│  📋 Orders │                                                      │
│  🛒 Menu   │                                                      │
│  📊 Charts │                                                      │
│            │                                                      │
└────────────┴─────────────────────────────────────────────────────┘
```

The sidebar nav switches between three content panels (single-page, show/hide with JS — no page reload).

---

## Panel 1 — Live Orders

Identical to the worker view layout, but with an extra ❌ **Cancel** button on every card.

Cancel behaviour:
```javascript
DELETE /api/admin/orders/{id}
```
After cancel: remove card from view.

Also shows `Delivered` orders at the bottom (grayed out, read-only, last 20).

Polls `GET /api/admin/orders` every 5 seconds.

---

## Panel 2 — Menu Management

### Product Table
Columns: Name | Category | Price | Status | Actions

```
Name            Category    Price   Status      Actions
──────────────────────────────────────────────────────
Espresso        Coffee      $2.50   ✅ Active   [Edit] [Deactivate]
Americano       Coffee      $3.00   ✅ Active   [Edit] [Deactivate]
Old Blend       Coffee      $2.00   ❌ Hidden   [Edit] [Activate]
```

### Add / Edit Product — Modal Form
Fields:
- Name (text, required)
- Category (dropdown: Coffee / Tea / Cold Drinks / Food / Desserts)
- Price (number, 2 decimal places, required)
- Image URL (text, optional)
- Available (checkbox)

On Save:
- Add → `POST /api/admin/products`
- Edit → `PUT /api/admin/products/{id}`
- Refresh the table after save

Deactivate/Activate button:
- `PATCH /api/admin/products/{id}/toggle`

---

## Panel 3 — Analytics

### KPI Row (3 cards, full-width)

```
┌──────────────────┐  ┌──────────────────┐  ┌──────────────────┐
│  Total Orders    │  │  Total Revenue   │  │  Avg Order Value │
│  142             │  │  $587.50         │  │  $4.14           │
└──────────────────┘  └──────────────────┘  └──────────────────┘
```

KPI card style: white card, large bold number, small gray label above, colored left border accent.

### Bar Chart — Daily Revenue (last 7 days)
- X-axis: dates (Mon, Tue, etc.)
- Y-axis: revenue in $
- Bar color: `#6F4E37` (coffee brown)
- Grid lines: light gray `#E5E7EB`
- Title: "Revenue — Last 7 Days"

### Donut Chart — Orders by Category
- Segments: Coffee / Tea / Cold Drinks / Food / Desserts
- Colors: `["#6F4E37", "#C09060", "#F59E0B", "#34D399", "#F87171"]`
- Legend below chart
- Title: "Order Share by Category"

### Chart.js Setup
```html
<script src="https://cdn.jsdelivr.net/npm/chart.js"></script>
```

Fetch data on panel load:
```javascript
GET /api/admin/analytics
```

Both charts should be in a 2-column grid on desktop (bar chart left, donut chart right).
KPI row spans full width above the charts.

### Power BI Aesthetic Rules
- White card backgrounds with subtle shadow
- Thin colored accent border on the left side of each card
- No chart borders/box outlines
- Clean sans-serif font (match the rest of the UI)
- Chart tooltips enabled (default Chart.js tooltips are fine)
- No animation on charts (set `animation: false` in Chart.js options) for a dashboard feel

---

## Login Page — Views/Admin/Login.cshtml

Simple centered form:

```
      ☕ BREWISTA
      ─────────────
      Username [________]
      Password [________]
               [Sign In]
      error message here (if any)
```

POST to `/Admin/Login`.
On success: redirect based on role (Admin → `/Admin`, Worker → `/Worker`).
