using Microsoft.EntityFrameworkCore;
using BREWISTA.Models;

namespace BREWISTA.Data;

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
