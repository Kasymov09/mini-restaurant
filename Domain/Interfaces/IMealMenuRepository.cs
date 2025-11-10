using Domain.Entities;

namespace Domain.Interfaces;

public interface IMealMenuRepository
{
    Task<List<MealMenu>> GetMealMenusAsync();
    Task<List<Meal>> GetMealsByMenuIdAsync(int menuId);
    Task<List<Menu>> GetMenusByMealIdAsync(int mealId);
    Task<MealMenu?> GetMealMenuByIdAsync(int menuId, int mealId);
    Task<bool> ExistsAsync(int menuId, int mealId);
    Task AddAsync(MealMenu mealMenu);
    Task RemoveAsync(MealMenu mealMenu);
}
