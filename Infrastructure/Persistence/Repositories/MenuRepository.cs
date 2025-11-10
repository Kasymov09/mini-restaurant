using Domain.Entities;
using Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories;

public class MenuRepository(ApplicationDbContext context) : IMenuRepository
{
    public async Task<List<Menu>> GetMenusAsync()
    {
        return await context.Menus.ToListAsync();
    }

    public async Task<Menu?> GetMenuAsync(int id)
    {
        return await context.Menus.FindAsync(id);
    }
    
    public async Task CreateMenuAsync(Menu menu)
    {
        await context.Menus.AddAsync(menu);
    }

    public Task UpdateMenuAsync(Menu menu)
    {
        context.Menus.Update(menu);
        return Task.CompletedTask;
    }

    public Task DeleteMenuAsync(Menu menu)
    {
        context.Menus.Remove(menu);
        return Task.CompletedTask;
    }
}