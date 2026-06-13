namespace FinaleProject.Models;

public abstract class Product
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public decimal Price { get; set; }
    public int DiscountPercent { get; set; }
    public decimal FinalPrice { get; set; }
    public int StockQuantity { get; set; }
    public bool IsActive { get; set; } = true;
    public int WarrantyMonths { get; set; }
    public int ManufacturerId { get; set; }
    public string ManufacturerName { get; set; } = "";
    public int CategoryId { get; set; }
    public string CategoryName { get; set; } = "";

    public void RecalculatePrice()
    {
        FinalPrice = Price * (1 - DiscountPercent / 100m);
    }
}
