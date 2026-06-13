namespace FinaleProject.Models;

public class Headset : Product
{
    public string ConnectionType { get; set; } = "";
    public bool HasMicrophone { get; set; }
    public bool IsSurround { get; set; }
    public string FrequencyRange { get; set; } = "";
    public string ConnectorType { get; set; } = "";
}
