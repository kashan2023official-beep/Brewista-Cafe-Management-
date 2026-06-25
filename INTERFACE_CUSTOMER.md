# INTERFACE_CUSTOMER.md — Customer Kiosk

> Read this during **Phase 3** alongside `STYLING.md`.
> File: `Views/Customer/Index.cshtml`

---

## Purpose

A no-login, always-on touchscreen menu. Customers browse, build a cart, and submit their order without any staff involvement.

---

## Layout Structure

```
┌─────────────────────────────────────────────────────┐
│  BREWISTA logo        "Touch to Order" tagline       │
├─────────────────────────────────────────────────────┤
│  [All] [Coffee] [Tea] [Cold Drinks] [Food] [Desserts]│  ← Category filter tabs
├────────────────────────────────────┬────────────────┤
│                                    │   YOUR ORDER    │
│   MENU GRID (product cards)        │  ─────────────  │
│   3 columns on desktop             │  Item 1  ×1  $X │
│   2 columns on tablet              │  Item 2  ×2  $X │
│                                    │  ─────────────  │
│                                    │  Total:    $XX  │
│                                    │  Table No: [__] │
│                                    │ [PLACE ORDER]   │
└────────────────────────────────────┴────────────────┘
```

---

## Behaviour

### On Load
1. `GET /api/products` → render product cards in the grid
2. All category tabs shown; "All" is active by default
3. Cart starts empty

### Category Filter Tabs
- Clicking a tab filters the visible cards (client-side filter, no new API call)
- Active tab has a brown background + white text
- Inactive tabs have a light background + dark text

### Product Card — tap to add
Each card shows:
- Product image (placeholder coffee cup SVG if no image)
- Product name (bold)
- Category label (small, muted)
- Price (e.g. `$3.75`)
- A `+` button (large, round, brown)

Tapping anywhere on the card (or the `+` button) adds 1 quantity to the cart.

### Cart Panel (right side)
- Shows a line per product: `[name]  [−] [qty] [+]  [$subtotal]`
- `−` button reduces quantity; removes item if quantity reaches 0
- Total updates instantly on any change
- Cart state stored in `sessionStorage` as JSON
- **Table Number** input: required, numeric, 1–20
- **PLACE ORDER** button: disabled if cart is empty or table number is invalid

### Order Submission
```javascript
POST /api/orders
Body: { tableNumber: N, items: [{ productId, quantity }] }
```
On success (201):
- Clear the cart from `sessionStorage`
- Show a full-screen success overlay: "✓ Order Placed! Your order is on its way." with table number
- After 4 seconds, fade out the overlay and reset the view (ready for the next customer)

On error:
- Show a brief red toast: "Something went wrong. Please try again."

---

## Do Not Include
- Login form
- Navigation to worker or admin screens
- Any price editing
- Any order history

---

## Accessibility / Touch Rules
- All tap targets minimum 48px tall
- Font size minimum 16px for body text, 20px+ for product names
- High contrast: dark text on light cards
- Cart panel always visible (not hidden behind a hamburger menu on tablet)
