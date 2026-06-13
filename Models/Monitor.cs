namespace FinaleProject.Models;

public class Monitor : Product
{
    public double ScreenInches { get; set; }
    public string Resolution { get; set; } = "";
    public int RefreshRateHz { get; set; }
    public string PanelType { get; set; } = "";
    public bool HasSpeakers { get; set; }
    public string ConnectionType { get; set; } = "";
}
