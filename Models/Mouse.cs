namespace FinaleProject.Models;

public class Mouse : Product
{
    public int MaxDpi { get; set; }
    public int ButtonCount { get; set; }
    public string ConnectionType { get; set; } = "";
    public bool IsRgb { get; set; }
    public double WeightGrams { get; set; }
}
