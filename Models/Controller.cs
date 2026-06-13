namespace FinaleProject.Models;

public class Controller : Product
{
    public string ConnectionType { get; set; } = "";
    public string Compatibility { get; set; } = "";
    public bool HasVibration { get; set; }
    public bool HasGyroscope { get; set; }
}
