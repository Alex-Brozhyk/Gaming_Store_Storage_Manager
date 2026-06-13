namespace FinaleProject.Models;

public class Notebook : Computer
{
    public double ScreenInches { get; set; }
    public string ScreenResolution { get; set; } = "";
    public string ScreenType { get; set; } = "";
    public bool HasNumpad { get; set; }
    public double BatteryWh { get; set; }
    public double WeightKg { get; set; }
}
