namespace FinaleProject.Models;

public class OrderItem
{
    public int Id { get; set; }
    public int OrderId { get; set; }
    public int ProductId { get; set; }
    public string ProductName { get; set; } = "";
    public decimal PriceAtPurchase { get; set; }
    public int Quantity { get; set; }
    public decimal Total => PriceAtPurchase * Quantity;
}
