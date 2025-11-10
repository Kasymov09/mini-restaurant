using System.ComponentModel.DataAnnotations;

namespace Domain.Entities;

public class Meal
{
    public int Id { get; set; }
    [Required]
    public string Name { get; set; } = null!;
    [Required]
    public string Description { get; set; } = null!;
    [Required]
    public decimal Price { get; set; }
    
    // navigations
    public ICollection<MealMenu> MealMenus { get; set; } = null!;
}