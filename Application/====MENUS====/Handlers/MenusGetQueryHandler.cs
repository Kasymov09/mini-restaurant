using Application.____MENUS____.Mappers;
using Application.Common.Results;
using Application.Interfaces;
using Application.Menus.DTOs;
using Application.Menus.Queries;
using Domain.Entities;
using Domain.Interfaces;

namespace Application.Menus.Handlers;

public class MenusGetQueryHandler(IMenuRepository menuRepository)
    : ICommandHandler<MenusGetQuery, Result<List<MenuGetDto>>>
{
    public async Task<Result<List<MenuGetDto>>> HandleAsync(MenusGetQuery command)
    {
        var menus =  await menuRepository.GetMenusAsync();

        var items = menus.ToDto();
        
        return Result<List<MenuGetDto>>.Ok(items);
    }
}