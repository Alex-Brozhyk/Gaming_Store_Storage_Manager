namespace FinaleProject.Models;

public class Cable : Product
{
    public string CableType { get; set; } = "";
    public double LengthM { get; set; }
    public string ConnectorA { get; set; } = "";
    public string ConnectorB { get; set; } = "";
}
