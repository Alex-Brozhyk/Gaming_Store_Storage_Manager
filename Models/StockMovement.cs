using System;
namespace FinaleProject.Models;

public class StockMovement
{
    public int Id { get; set; }
    public int ProductId { get; set; }
    public string ProductName { get; set; } = "";
    public string MovementType { get; set; } = "";
    public int Quantity { get; set; }
    public DateTime MovementDate { get; set; }
    public string Note { get; set; } = "";
}
