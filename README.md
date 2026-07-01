# ☕ Brewista Cafe Management System

Brewista is a modern, responsive web application built with **ASP.NET Core MVC** and **Tailwind CSS** designed to streamline cafe operations. It features a dual-interface system: a self-service customer kiosk for placing orders, and a comprehensive admin dashboard for managing the menu, tracking live orders, and viewing business analytics.

## ✨ Key Features

### 🛒 Customer Interface (Kiosk)
- **Interactive Menu**: Browse products across categories (Coffee, Tea, Cold Drinks, Food, Desserts).
- **Shopping Cart**: Add and remove items with real-time total calculation.
- **Order Placement**: Simple table number entry and seamless order submission with instant feedback.
- **Session Persistence**: Cart data is saved locally so users don't lose their items on refresh.

### 🔐 Admin Dashboard
- **Live Order Tracking**: Auto-updating grid of incoming orders. Admins can update order statuses (`New` ➔ `Preparing` ➔ `Ready` ➔ `Delivered`) or cancel orders.
- **Menu Management**: Full CRUD interface to add new products, update prices, change categories, or quickly toggle item availability.
- **Analytics & Insights**: 
  - Key Performance Indicators (KPIs): Total Revenue, Total Orders, Average Order Value.
  - Visual charts powered by **Chart.js**: 7-day revenue bar chart and category breakdown donut chart.

## 🛠️ Technology Stack
- **Backend**: C# 13, .NET 10, ASP.NET Core MVC
- **Database**: Entity Framework Core with SQL Server (LocalDB)
- **Frontend**: HTML5, Vanilla JavaScript, Tailwind CSS (via CDN), Chart.js
- **Authentication**: Cookie-based authentication

## 🚀 Getting Started

### Prerequisites
- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- SQL Server LocalDB (installed with Visual Studio)

### Installation & Setup

1. **Clone the repository:**
   ```bash
   git clone https://github.com/kashan2023official-beep/Brewista-Cafe-Management-.git
   cd Brewista-Cafe-Management-
   ```

2. **Restore dependencies:**
   ```bash
   dotnet restore
   ```

3. **Apply database migrations:**
   This will create the database and seed it with default menu items.
   ```bash
   dotnet ef database update
   ```

4. **Run the application:**
   ```bash
   dotnet run --urls "http://localhost:5094"
   ```

The application will be available at `http://localhost:5094`.

## 🔑 Default Credentials

To access the Admin Dashboard at `http://localhost:5094/Admin`, use the following default credentials:

- **Username**: `admin`
- **Password**: `admin123`

*(Note: The system previously featured a separate Worker role, but this has been streamlined into the Admin interface for simplicity.)*

## 📁 Project Structure
- `Controllers/`: Contains the MVC and API controllers handling routing and logic.
- `Models/`: Entity definitions (Product, Order, OrderItem) and ViewModels.
- `Views/`: Razor views for the Customer and Admin interfaces.
- `Data/`: Entity Framework `DbContext` and initial seed data.
