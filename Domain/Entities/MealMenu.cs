namespace Domain.Entities;

public class MealMenu
{
    public int MealId { get; set; }
    public Meal Meal { get; set; } = null!;

    public int MenuId { get; set; }
    public Menu Menu { get; set; } = null!;
}