# QUICKSTART.md — How to Use These Files in Antigravity

## Setup (do this once)

1. Create a new ASP.NET Core MVC project:
   ```bash
   dotnet new mvc -n Brewista
   cd Brewista
   ```

2. Install EF Core packages:
   ```bash
   dotnet add package Microsoft.EntityFrameworkCore.SqlServer
   dotnet add package Microsoft.EntityFrameworkCore.Tools
   dotnet add package Microsoft.AspNetCore.Authentication.Cookies
   ```

3. Copy all `.md` files into the root of the project folder.

---

## How to Prompt Antigravity

After opening the project folder in Antigravity, open the Agent Manager and use this prompt:

---

**Prompt to paste into Antigravity Agent Manager:**

> Read `BREWISTA.md` first, then follow the build order defined in it exactly.
> Start with Phase 1 (DATABASE.md). Do not skip phases or combine them.
> After each phase, pause and confirm the phase is complete before starting the next one.
> Use the exact technology stack, database schema, API routes, and UI layouts described in the .md files.
> Do not invent features, add extra libraries, or deviate from the specs.

---

## File Reference Summary

| File | When to Read | What It Covers |
|------|-------------|----------------|
| `BREWISTA.md` | First — always | Overall architecture, tech stack, build order |
| `DATABASE.md` | Phase 1 | SQL schema, EF Core models, seed data |
| `BACKEND.md` | Phase 2 | All controllers, API endpoints, auth |
| `INTERFACE_CUSTOMER.md` | Phase 3 | Customer kiosk UI and behaviour |
| `INTERFACE_WORKER.md` | Phase 4 | Worker tablet UI and behaviour |
| `INTERFACE_ADMIN.md` | Phase 5 | Admin dashboard, charts, product management |
| `STYLING.md` | Phases 3–5 | Tailwind classes, colors, component patterns |

---

## Troubleshooting Tips

- If EF migrations fail: check the connection string in `appsettings.json` points to a running SQL Server or LocalDB instance
- If charts don't render: make sure `GET /api/admin/analytics` returns data and the Chart.js CDN script loads before your chart code
- If polling doesn't update: check the `setInterval` is calling the right endpoint and the auth cookie is being sent with requests
- If login redirects loop: ensure `UseAuthentication()` and `UseAuthorization()` are in the correct order in `Program.cs` (Auth before Authorization)
