using Domain.Entities;

namespace Domain.Interfaces;

public interface IMealRepository
{
    Task<IEnumerable<Meal>> GetMealsAsync();
    Task<Meal?> GetMealAsync(int id);
    Task AddMealAsync(Meal meal);
    Task UpdateMealAsync(Meal meal);
    Task DeleteMealAsync(Meal meal);
}