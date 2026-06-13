namespace FinaleProject.Models;

public class ExternalSSD : Product
{
    public int CapacityGb { get; set; }
    public string ConnectionType { get; set; } = "";
    public int ReadSpeedMbs { get; set; }
    public int WriteSpeedMbs { get; set; }
}
