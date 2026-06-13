namespace FinaleProject.Models;

public class VRHeadset : Product
{
    public string Resolution { get; set; } = "";
    public int RefreshRateHz { get; set; }
    public string ConnectionType { get; set; } = "";
    public bool HasControllers { get; set; }
    public string Compatibility { get; set; } = "";
}
