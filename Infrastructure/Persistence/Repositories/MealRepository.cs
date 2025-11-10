using Domain.Entities;
using Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories;

public class MealRepository(ApplicationDbContext context) : IMealRepository
{
    public async Task<IEnumerable<Meal>> GetMealsAsync()
    {
        return await context.Meals.ToListAsync();
    }

    public async Task<Meal?> GetMealAsync(int id)
    {
        return await context.Meals.FindAsync(id);
    }

    public async Task AddMealAsync(Meal meal)
    {
        await context.Meals.AddAsync(meal);
    }

    public Task UpdateMealAsync(Meal meal)
    {
        context.Meals.Update(meal);
        return Task.CompletedTask;
    }

    public Task DeleteMealAsync(Meal meal)
    {
        context.Meals.Remove(meal);
        return Task.CompletedTask;
    }
}