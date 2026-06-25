using System;
using System.Collections.Generic;

namespace BREWISTA.Models;

public class Order
{
    public int Id { get; set; }
    public int TableNumber { get; set; }
    public string Status { get; set; } = "New";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
}
