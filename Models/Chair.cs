namespace FinaleProject.Models;

public class Chair : Product
{
    public int MaxLoadKg { get; set; }
    public string Material { get; set; } = "";
    public string ArmrestType { get; set; } = "";
    public bool HasLumbarSupport { get; set; }
    public bool IsReclinable { get; set; }
}
