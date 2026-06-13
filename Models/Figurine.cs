namespace FinaleProject.Models;

public class Figurine : Product
{
    public double HeightCm { get; set; }
    public string Material { get; set; } = "";
    public string Character { get; set; } = "";
    public string Franchise { get; set; } = "";
}
