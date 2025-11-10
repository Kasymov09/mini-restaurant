using Domain.Entities;
using Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories;

public class MealMenuRepository(ApplicationDbContext context) : IMealMenuRepository
{
    public async Task<List<MealMenu>> GetMealMenusAsync()
    {
        return await context.MealMenu
            .Include(mm => mm.Meal)
            .Include(mm => mm.Menu)
            .ToListAsync();
    }

    public async Task<List<Meal>> GetMealsByMenuIdAsync(int menuId)
    {
        return await context.MealMenu
            .Where(mm => mm.MenuId == menuId)
            .Select(mm => mm.Meal)
            .ToListAsync();
    }

    public async Task<List<Menu>> GetMenusByMealIdAsync(int mealId)
    {
        return await context.MealMenu
            .Where(mm => mm.MealId == mealId)
            .Select(mm => mm.Menu)
            .ToListAsync();
    }

    public async Task<MealMenu?> GetMealMenuByIdAsync(int menuId, int mealId)
    {
        return await context.MealMenu.FindAsync(menuId, mealId);
    }

    public async Task<bool> ExistsAsync(int menuId, int mealId)
    {
        return await context.MealMenu
            .AnyAsync(mm => mm.MenuId == menuId && mm.MealId == mealId);
    }

    public Task AddAsync(MealMenu mealMenu)
    {
        context.MealMenu.Add(mealMenu);
        return Task.CompletedTask;
    }

    public Task RemoveAsync(MealMenu  mealMenu)
    {
        context.MealMenu.Remove(mealMenu);
        return Task.CompletedTask;
    }
}