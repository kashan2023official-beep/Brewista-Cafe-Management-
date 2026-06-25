# STYLING.md — Design System & Tailwind Rules

> Reference this file during **all frontend phases** (3, 4, 5).

---

## Tailwind CDN

Add this to every Razor View's `<head>`:
```html
<script src="https://cdn.tailwindcss.com"></script>
```

Do not set up a Tailwind build pipeline. CDN only.

---

## Brand Colors

| Name | Hex | Tailwind equivalent |
|------|-----|---------------------|
| Espresso (primary) | `#3B1F0A` | use inline `style` or config |
| Coffee Brown | `#6F4E37` | — |
| Latte | `#C09060` | — |
| Cream | `#FDF6EC` | — |
| Off-white bg | `#F9F5F0` | `bg-stone-50` |
| Card bg | `#FFFFFF` | `bg-white` |
| Border | `#E5E7EB` | `border-gray-200` |
| Text primary | `#1C1C1E` | `text-gray-900` |
| Text muted | `#6B7280` | `text-gray-500` |

For the custom brand colors, use Tailwind's `style` attribute directly:
```html
<button style="background-color: #6F4E37;" class="text-white rounded-lg px-4 py-2">
  Place Order
</button>
```

---

## Typography

- Font family: Use system sans-serif (`font-sans` class)
- Page titles: `text-2xl font-bold text-gray-900`
- Section headers: `text-lg font-semibold text-gray-800`
- Body: `text-base text-gray-700`
- Muted / labels: `text-sm text-gray-500`
- Prices: `text-lg font-bold` with brand color

---

## Shared Components

### Page Shell (all interfaces)
```html
<body class="bg-stone-50 min-h-screen font-sans">
  <header class="bg-white border-b border-gray-200 px-6 py-4 flex items-center justify-between shadow-sm">
    <span class="text-xl font-bold" style="color: #3B1F0A;">☕ BREWISTA</span>
    <!-- right side varies per interface -->
  </header>
  <main class="p-6">
    <!-- content -->
  </main>
</body>
```

### Product Card (Customer)
```html
<div class="bg-white rounded-2xl shadow-sm border border-gray-100 p-4 flex flex-col gap-3 cursor-pointer hover:shadow-md transition-shadow">
  <div class="bg-stone-100 rounded-xl h-32 flex items-center justify-center text-4xl">☕</div>
  <div>
    <p class="font-semibold text-gray-900 text-base">Cappuccino</p>
    <p class="text-xs text-gray-400">Coffee</p>
  </div>
  <div class="flex items-center justify-between mt-auto">
    <span class="font-bold text-lg" style="color: #6F4E37;">$3.75</span>
    <button class="w-10 h-10 rounded-full text-white text-xl font-bold flex items-center justify-center"
            style="background-color: #6F4E37;">+</button>
  </div>
</div>
```

### Category Tab (active)
```html
<button class="px-4 py-2 rounded-full text-sm font-medium text-white"
        style="background-color: #6F4E37;">Coffee</button>
```

### Category Tab (inactive)
```html
<button class="px-4 py-2 rounded-full text-sm font-medium text-gray-600 bg-gray-100 hover:bg-gray-200">Tea</button>
```

### Order Card (Worker / Admin)
```html
<div class="bg-white rounded-xl shadow-sm border-l-4 border-red-500 p-4 flex flex-col gap-2">
  <div class="flex justify-between items-start">
    <div>
      <p class="font-bold text-gray-900">Order #42</p>
      <p class="text-sm text-gray-500">Table 5</p>
    </div>
    <span class="text-xs font-semibold bg-red-100 text-red-600 px-2 py-1 rounded-full">NEW</span>
  </div>
  <hr class="border-gray-100">
  <ul class="text-sm text-gray-700 space-y-1">
    <li>2× Espresso</li>
    <li>1× Croissant</li>
  </ul>
  <div class="flex justify-between items-center mt-2">
    <span class="text-xs text-gray-400">2 min ago</span>
    <span class="font-semibold" style="color: #6F4E37;">$8.00</span>
  </div>
  <button class="w-full py-2 rounded-lg text-white text-sm font-semibold mt-1"
          style="background-color: #6F4E37;">→ Start Preparing</button>
</div>
```

### KPI Card (Admin)
```html
<div class="bg-white rounded-xl shadow-sm border-l-4 p-5" style="border-color: #6F4E37;">
  <p class="text-xs text-gray-500 uppercase tracking-wide mb-1">Total Orders</p>
  <p class="text-3xl font-bold text-gray-900">142</p>
</div>
```

### Primary Button
```html
<button class="px-6 py-3 rounded-xl text-white font-semibold text-base transition-opacity hover:opacity-90"
        style="background-color: #6F4E37;">
  Place Order
</button>
```

### Danger / Cancel Button
```html
<button class="px-4 py-2 rounded-lg text-white text-sm font-medium bg-red-500 hover:bg-red-600">
  Cancel Order
</button>
```

### Modal Overlay
```html
<div class="fixed inset-0 bg-black/40 flex items-center justify-center z-50">
  <div class="bg-white rounded-2xl shadow-xl p-6 w-full max-w-md mx-4">
    <!-- form content -->
  </div>
</div>
```

---

## Layout Rules per Interface

### Customer — Split Layout
```html
<div class="flex h-[calc(100vh-64px)]">
  <!-- Menu area -->
  <div class="flex-1 overflow-y-auto p-6">...</div>
  <!-- Cart sidebar -->
  <div class="w-80 bg-white border-l border-gray-200 p-4 flex flex-col">...</div>
</div>
```

### Worker — Card Grid
```html
<div class="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-3 gap-4 p-6">
  <!-- order cards -->
</div>
```

### Admin — Sidebar + Content
```html
<div class="flex h-[calc(100vh-64px)]">
  <!-- Sidebar -->
  <nav class="w-56 bg-white border-r border-gray-200 p-4 flex flex-col gap-2">...</nav>
  <!-- Main content -->
  <div class="flex-1 overflow-y-auto p-6">...</div>
</div>
```

---

## Success Toast / Overlay

Order placed success overlay (Customer):
```html
<div id="success-overlay" class="fixed inset-0 flex flex-col items-center justify-center text-white z-50 hidden"
     style="background-color: #3B1F0A;">
  <div class="text-7xl mb-4">✓</div>
  <p class="text-3xl font-bold mb-2">Order Placed!</p>
  <p class="text-lg opacity-80">Your order is on its way to Table 5</p>
</div>
```

Show with `classList.remove('hidden')`, hide after 4 seconds.

---

## General Rules

1. **No custom CSS files.** All styling through Tailwind classes and inline `style` for brand colors.
2. **Rounded corners everywhere:** cards `rounded-xl`, buttons `rounded-lg` or `rounded-full`.
3. **Subtle shadows:** `shadow-sm` on cards, `shadow-md` on modals.
4. **Transitions:** `transition-shadow`, `transition-opacity` on interactive elements.
5. **Touch targets:** Buttons minimum `py-3` (48px+ height) on customer and worker screens.
6. **Consistent spacing:** Use `gap-4` for grids, `p-6` for page padding, `p-4` for card inner padding.
