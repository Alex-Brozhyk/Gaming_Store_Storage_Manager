using System;
using System.Collections.Generic;

namespace FinaleProject.Models;

public class Order
{
    public int Id { get; set; }
    public int CustomerId { get; set; }
    public string CustomerName { get; set; } = "";
    public string CustomerEmail { get; set; } = "";
    public DateTime OrderDate { get; set; }
    public string Status { get; set; } = "Очікує підтвердження";
    public decimal TotalAmount { get; set; }
    public List<OrderItem> Items { get; set; } = new();
}
