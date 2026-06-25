# INTERFACE_WORKER.md — Worker Tablet

> Read this during **Phase 4** alongside `STYLING.md`.
> File: `Views/Worker/Index.cshtml`

---

## Purpose

A live order queue for baristas. Shows only active orders. Workers tap to advance each order through its stages.

---

## Layout Structure

```
┌──────────────────────────────────────────────────────────┐
│  BREWISTA — Worker View      [Logout]     🔄 Live ●      │
├──────────────────────────────────────────────────────────┤
│  [All]   [New (3)]   [Preparing (2)]   [Ready (1)]       │  ← Status filter tabs
├──────────────────────────────────────────────────────────┤
│  ┌──────────────┐  ┌──────────────┐  ┌──────────────┐   │
│  │ Order #42    │  │ Order #41    │  │ Order #39    │   │
│  │ Table 5      │  │ Table 3      │  │ Table 8      │   │
│  │ ● NEW        │  │ ● PREPARING  │  │ ● READY      │   │
│  │ ─────────    │  │ ─────────    │  │ ─────────    │   │
│  │ 2× Espresso  │  │ 1× Latte     │  │ 1× Croissant │   │
│  │ 1× Croissant │  │ 2× Muffin    │  │ 1× Cold Brew │   │
│  │ ─────────    │  │ ─────────    │  │ ─────────    │   │
│  │ Total: $8.00 │  │ Total: $9.50 │  │ Total: $7.25 │   │
│  │ 2 min ago    │  │ 5 min ago    │  │ 8 min ago    │   │
│  │ [→ PREPARING]│  │ [→ READY]    │  │ [→ DELIVERED]│   │
│  └──────────────┘  └──────────────┘  └──────────────┘   │
└──────────────────────────────────────────────────────────┘
```

---

## Behaviour

### Polling
Every 5 seconds:
```javascript
GET /api/orders
```
Re-render the cards if the response has changed (compare JSON to avoid flicker).
Show a pulsing green dot `●` next to "Live" in the header while connected.

### Status Filter Tabs
- "All" shows everything (New + Preparing + Ready)
- Other tabs filter client-side (no new fetch)
- Tab badge shows live count per status

### Order Card
Each card shows:
- Order number and table number (header)
- Status badge with color (see color rules below)
- Item list: `[quantity]× [product name]`
- Order total
- Time since order was placed (e.g. "3 min ago" — recalculate from `createdAt` each render)
- One action button to advance to the next status (see below)

### Status Colors
| Status | Badge color | Card left-border color |
|--------|-------------|------------------------|
| New | Red `#EF4444` | Red |
| Preparing | Amber `#F59E0B` | Amber |
| Ready | Green `#22C55E` | Green |
| Delivered | Gray `#9CA3AF` | Gray (not shown on this screen) |

### Action Button Labels
| Current Status | Button Text |
|----------------|-------------|
| New | → Start Preparing |
| Preparing | → Mark Ready |
| Ready | → Mark Delivered |

On button tap:
```javascript
PATCH /api/orders/{id}/status
Body: { status: "Preparing" }  // next status
```
Optimistically update the card immediately, then re-fetch on next poll cycle.

### Empty State
If no active orders: show a centered message:
```
☕ No active orders right now.
Waiting for customers...
```

---

## Do Not Include
- Ability to edit products or prices
- Any customer-facing content
- Order creation
