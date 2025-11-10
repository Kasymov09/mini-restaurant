namespace Domain.Entities;

public class Menu
{
    public int Id { get; set; }
    public string Title { get; set; } = null!;
    public string? Description { get; set; } 
    public DateTime StartTime { get; set; }
    public DateTime EndTime { get; set; }

    // navigations
    public ICollection<MealMenu> MealMenus { get; set; } = null!;
    
}