using Domain.Entities;

namespace Domain.Interfaces;

public interface IMenuRepository
{
    Task<List<Menu>> GetMenusAsync();
    Task<Menu?> GetMenuAsync(int id);
    Task CreateMenuAsync(Menu menu);
    Task UpdateMenuAsync(Menu menu);
    Task DeleteMenuAsync(Menu menu);
}