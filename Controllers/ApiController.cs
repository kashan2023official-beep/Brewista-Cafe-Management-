using BREWISTA.Data;
using BREWISTA.Models;
using BREWISTA.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BREWISTA.Controllers;

[ApiController]
[Route("api")]
public class ApiController : ControllerBase
{
    private readonly BrewistaDbContext _db;

    public ApiController(BrewistaDbContext db)
    {
        _db = db;
    }

    [HttpGet("products")]
    public async Task<IActionResult> GetAvailableProducts()
    {
        var products = await _db.Products.Where(p => p.Available).ToListAsync();
        return Ok(products);
    }

    [HttpGet("admin/products")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> GetAllProducts()
    {
        var products = await _db.Products.ToListAsync();
        return Ok(products);
    }

    [HttpPost("admin/products")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> CreateProduct([FromBody] Product product)
    {
        _db.Products.Add(product);
        await _db.SaveChangesAsync();
        return CreatedAtAction(nameof(GetAllProducts), new { id = product.Id }, product);
    }

    [HttpPut("admin/products/{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> UpdateProduct(int id, [FromBody] Product product)
    {
        var existing = await _db.Products.FindAsync(id);
        if (existing == null) return NotFound();

        existing.Name = product.Name;
        existing.Category = product.Category;
        existing.Price = product.Price;
        existing.ImageUrl = product.ImageUrl;
        existing.Available = product.Available;

        await _db.SaveChangesAsync();
        return Ok(existing);
    }

    [HttpPatch("admin/products/{id}/toggle")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> ToggleProductAvailability(int id)
    {
        var product = await _db.Products.FindAsync(id);
        if (product == null) return NotFound();

        product.Available = !product.Available;
        await _db.SaveChangesAsync();
        return Ok(product);
    }

    [HttpPost("orders")]
    public async Task<IActionResult> SubmitOrder([FromBody] PlaceOrderRequest req)
    {
        var order = new Order
        {
            TableNumber = req.TableNumber,
            Status = "New",
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        foreach (var item in req.Items)
        {
            order.OrderItems.Add(new OrderItem
            {
                ProductId = item.ProductId,
                Quantity = item.Quantity
            });
        }

        _db.Orders.Add(order);
        await _db.SaveChangesAsync();

        return StatusCode(201, new { orderId = order.Id });
    }

    [HttpGet("orders")]
    [Authorize(Roles = "Worker,Admin")]
    public async Task<IActionResult> GetActiveOrders()
    {
        var activeStatuses = new[] { "New", "Preparing", "Ready" };
        var orders = await _db.Orders
            .Include(o => o.OrderItems)
            .ThenInclude(oi => oi.Product)
            .Where(o => activeStatuses.Contains(o.Status))
            .OrderBy(o => o.CreatedAt)
            .Select(o => new
            {
                id = o.Id,
                tableNumber = o.TableNumber,
                status = o.Status,
                createdAt = o.CreatedAt,
                items = o.OrderItems.Select(oi => new
                {
                    productId = oi.ProductId,
                    productName = oi.Product.Name,
                    quantity = oi.Quantity,
                    price = oi.Product.Price
                }).ToList(),
                total = o.OrderItems.Sum(oi => oi.Quantity * oi.Product.Price)
            })
            .ToListAsync();

        return Ok(orders);
    }

    [HttpPatch("orders/{id}/status")]
    [Authorize(Roles = "Worker,Admin")]
    public async Task<IActionResult> UpdateOrderStatus(int id, [FromBody] UpdateStatusRequest req)
    {
        var validStatuses = new[] { "New", "Preparing", "Ready", "Delivered" };
        if (!validStatuses.Contains(req.Status)) return BadRequest("Invalid status");

        var order = await _db.Orders.FindAsync(id);
        if (order == null) return NotFound();

        order.Status = req.Status;
        order.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();

        return Ok(new { status = order.Status });
    }

    [HttpGet("admin/orders")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> GetAllOrders()
    {
        var orders = await _db.Orders
            .Include(o => o.OrderItems)
            .ThenInclude(oi => oi.Product)
            .OrderByDescending(o => o.CreatedAt)
            .Select(o => new
            {
                id = o.Id,
                tableNumber = o.TableNumber,
                status = o.Status,
                createdAt = o.CreatedAt,
                items = o.OrderItems.Select(oi => new
                {
                    productId = oi.ProductId,
                    productName = oi.Product.Name,
                    quantity = oi.Quantity,
                    price = oi.Product.Price
                }).ToList(),
                total = o.OrderItems.Sum(oi => oi.Quantity * oi.Product.Price)
            })
            .ToListAsync();

        return Ok(orders);
    }

    [HttpDelete("admin/orders/{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeleteOrder(int id)
    {
        var order = await _db.Orders.Include(o => o.OrderItems).FirstOrDefaultAsync(o => o.Id == id);
        if (order == null) return NotFound();

        _db.OrderItems.RemoveRange(order.OrderItems);
        _db.Orders.Remove(order);
        await _db.SaveChangesAsync();

        return NoContent();
    }

    [HttpGet("admin/analytics")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> GetAnalytics()
    {
        var deliveredOrders = await _db.Orders
            .Include(o => o.OrderItems)
            .ThenInclude(oi => oi.Product)
            .Where(o => o.Status == "Delivered")
            .ToListAsync();

        var totalOrders = deliveredOrders.Count;
        var totalRevenue = deliveredOrders.Sum(o => o.OrderItems.Sum(oi => oi.Quantity * oi.Product.Price));
        var averageOrderValue = totalOrders > 0 ? totalRevenue / totalOrders : 0;

        var sevenDaysAgo = DateTime.UtcNow.AddDays(-7).Date;
        
        var allOrdersWithItems = await _db.Orders
            .Include(o => o.OrderItems)
            .ThenInclude(oi => oi.Product)
            .Where(o => o.CreatedAt >= sevenDaysAgo)
            .ToListAsync();

        var dailySales = allOrdersWithItems
            .GroupBy(o => o.CreatedAt.Date)
            .Select(g => new
            {
                date = g.Key.ToString("yyyy-MM-dd"),
                revenue = g.Sum(o => o.OrderItems.Sum(oi => oi.Quantity * oi.Product.Price))
            })
            .OrderBy(x => x.date)
            .ToList();

        var allItems = await _db.OrderItems
            .Include(oi => oi.Product)
            .ToListAsync();

        var categoryBreakdown = allItems
            .GroupBy(oi => oi.Product.Category)
            .Select(g => new
            {
                category = g.Key,
                orderCount = g.Count()
            })
            .ToList();

        return Ok(new
        {
            kpi = new
            {
                totalOrders,
                totalRevenue,
                averageOrderValue = Math.Round(averageOrderValue, 2)
            },
            dailySales,
            categoryBreakdown
        });
    }
}
