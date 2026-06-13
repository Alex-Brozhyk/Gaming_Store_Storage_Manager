namespace FinaleProject.Models;

public class GameConsole : Product
{
    public string Generation { get; set; } = "";
    public int StorageGb { get; set; }
    public bool Supports4K { get; set; }
    public bool SupportsVR { get; set; }
    public string Platform { get; set; } = "";
}
