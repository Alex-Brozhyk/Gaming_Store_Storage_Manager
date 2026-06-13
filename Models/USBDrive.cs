namespace FinaleProject.Models;

public class USBDrive : Product
{
    public int CapacityGb { get; set; }
    public string UsbVersion { get; set; } = "";
    public int ReadSpeedMbs { get; set; }
    public int WriteSpeedMbs { get; set; }
}
