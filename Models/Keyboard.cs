namespace FinaleProject.Models;

public class Keyboard : Product
{
    public string ConnectionType { get; set; } = "";
    public string SwitchType { get; set; } = "";
    public bool HasBacklight { get; set; }
    public string BacklightType { get; set; } = "";
    public bool HasNumpad { get; set; }
    public string Layout { get; set; } = "";
}
