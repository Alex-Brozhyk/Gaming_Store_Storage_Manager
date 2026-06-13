namespace FinaleProject.Models;

public class BatteryAccessory : Product
{
    public string BatteryType { get; set; } = "";
    public int CapacityMah { get; set; }
    public bool IsRechargeable { get; set; }
    public int PackCount { get; set; }
}
