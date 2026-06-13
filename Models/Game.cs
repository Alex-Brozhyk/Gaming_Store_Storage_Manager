namespace FinaleProject.Models;

public class Game : Product
{
    public string Platform { get; set; } = "";
    public string Genre { get; set; } = "";
    public string AgeRating { get; set; } = "";
    public bool IsPhysical { get; set; }
}
