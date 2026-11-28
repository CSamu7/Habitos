namespace Habits.Models;

public partial class Category
{
    public int IdCategory { get; set; }

    public string Name { get; set; } = null!;
    public Color Color { get; set; } = null!;
    public string IdUser { get; set; } = null!;
    public bool IsActive { get; set; } = true;
    public virtual User IdUserNavigation { get; set; } = null!;
    public virtual ICollection<Routine> Routines { get; set; } = new List<Routine>(); 
}
