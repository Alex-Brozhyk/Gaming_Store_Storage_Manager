namespace FinaleProject.Models;

public class Desk : Product
{
    public int WidthCm { get; set; }
    public int DepthCm { get; set; }
    public int HeightCm { get; set; }
    public string Material { get; set; } = "";
    public bool IsAdjustable { get; set; }
}
