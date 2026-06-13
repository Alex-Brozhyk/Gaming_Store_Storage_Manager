namespace FinaleProject.Models;

public class Microphone : Product
{
    public string ConnectionType { get; set; } = "";
    public string Pattern { get; set; } = "";
    public string FrequencyRange { get; set; } = "";
    public bool HasStand { get; set; }
}
