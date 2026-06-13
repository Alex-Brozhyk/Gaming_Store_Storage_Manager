namespace FinaleProject.Models;

public abstract class Computer : Product
{
    public string Cpu { get; set; } = "";
    public int RamGb { get; set; }
    public string Gpu { get; set; } = "";
    public int StorageGb { get; set; }
    public string StorageType { get; set; } = "";
    public string Os { get; set; } = "";
}
