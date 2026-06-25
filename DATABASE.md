# DATABASE.md — Schema, Models & Seed Data

> Read this during **Phase 1** of the build order defined in `BREWISTA.md`.

---

## SQL Server Tables

### Products
```sql
CREATE TABLE Products (
    Id          INT IDENTITY PRIMARY KEY,
    Name        NVARCHAR(100) NOT NULL,
    Category    NVARCHAR(50)  NOT NULL,   -- 'Coffee', 'Tea', 'Cold Drinks', 'Food', 'Desserts'
    Price       DECIMAL(6,2)  NOT NULL,
    ImageUrl    NVARCHAR(255) NULL,        -- relative path e.g. /images/latte.jpg
    Available   BIT           NOT NULL DEFAULT 1
);
```

### Orders
```sql
CREATE TABLE Orders (
    Id          INT IDENTITY PRIMARY KEY,
    TableNumber INT           NOT NULL,   -- 1 to 20
    Status      NVARCHAR(20)  NOT NULL DEFAULT 'New',  -- New|Preparing|Ready|Delivered
    CreatedAt   DATETIME2     NOT NULL DEFAULT GETUTCDATE(),
    UpdatedAt   DATETIME2     NOT NULL DEFAULT GETUTCDATE()
);
```

### OrderItems
```sql
CREATE TABLE OrderItems (
    Id          INT IDENTITY PRIMARY KEY,
    OrderId     INT           NOT NULL REFERENCES Orders(Id),
    ProductId   INT           NOT NULL REFERENCES Products(Id),
    Quantity    INT           NOT NULL DEFAULT 1
);
```

---

## C# Model Classes

### Product.cs
```csharp
public class Product
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public string? ImageUrl { get; set; }
    public bool Available { get; set; } = true;
}
```

### Order.cs
```csharp
public class Order
{
    public int Id { get; set; }
    public int TableNumber { get; set; }
    public string Status { get; set; } = "New";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
}
```

### OrderItem.cs
```csharp
public class OrderItem
{
    public int Id { get; set; }
    public int OrderId { get; set; }
    public int ProductId { get; set; }
    public int Quantity { get; set; } = 1;

    public Order Order { get; set; } = null!;
    public Product Product { get; set; } = null!;
}
```

---

## BrewistaDbContext.cs

```csharp
public class BrewistaDbContext : DbContext
{
    public BrewistaDbContext(DbContextOptions<BrewistaDbContext> options) : base(options) { }

    public DbSet<Product> Products => Set<Product>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<OrderItem>()
            .HasOne(oi => oi.Order)
            .WithMany(o => o.OrderItems)
            .HasForeignKey(oi => oi.OrderId);

        modelBuilder.Entity<OrderItem>()
            .HasOne(oi => oi.Product)
            .WithMany()
            .HasForeignKey(oi => oi.ProductId);

        // Seed data
        modelBuilder.Entity<Product>().HasData(SeedProducts());
    }

    private static Product[] SeedProducts() => new[]
    {
        new Product { Id=1,  Name="Espresso",         Category="Coffee",      Price=2.50m, Available=true },
        new Product { Id=2,  Name="Americano",         Category="Coffee",      Price=3.00m, Available=true },
        new Product { Id=3,  Name="Cappuccino",        Category="Coffee",      Price=3.75m, Available=true },
        new Product { Id=4,  Name="Latte",             Category="Coffee",      Price=4.00m, Available=true },
        new Product { Id=5,  Name="Flat White",        Category="Coffee",      Price=4.00m, Available=true },
        new Product { Id=6,  Name="Mocha",             Category="Coffee",      Price=4.50m, Available=true },
        new Product { Id=7,  Name="Green Tea",         Category="Tea",         Price=2.75m, Available=true },
        new Product { Id=8,  Name="Chai Latte",        Category="Tea",         Price=3.50m, Available=true },
        new Product { Id=9,  Name="Iced Latte",        Category="Cold Drinks", Price=4.25m, Available=true },
        new Product { Id=10, Name="Cold Brew",         Category="Cold Drinks", Price=4.50m, Available=true },
        new Product { Id=11, Name="Mango Smoothie",    Category="Cold Drinks", Price=4.75m, Available=true },
        new Product { Id=12, Name="Croissant",         Category="Food",        Price=2.50m, Available=true },
        new Product { Id=13, Name="Avocado Toast",     Category="Food",        Price=6.50m, Available=true },
        new Product { Id=14, Name="Blueberry Muffin",  Category="Desserts",    Price=3.00m, Available=true },
        new Product { Id=15, Name="Chocolate Brownie", Category="Desserts",    Price=3.25m, Available=true },
    };
}
```

---

## Program.cs — EF Core Registration

Add these lines in `Program.cs` before `builder.Build()`:

```csharp
builder.Services.AddDbContext<BrewistaDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
```

Add to `appsettings.json`:
```json
"ConnectionStrings": {
  "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=BrewistaDb;Trusted_Connection=True;MultipleActiveResultSets=true"
}
```

---

## Migrations

Run in terminal after creating the DbContext:

```bash
dotnet ef migrations add InitialCreate
dotnet ef database update
```

This creates the database and seeds all 15 products automatically.

---

## Status Values Reference

Always use these exact string values (case-sensitive) throughout the entire codebase:

| Status | Meaning |
|--------|---------|
| `New` | Just submitted by customer |
| `Preparing` | Worker has started making it |
| `Ready` | Order is ready for pickup/delivery |
| `Delivered` | Handed to customer, order complete |
