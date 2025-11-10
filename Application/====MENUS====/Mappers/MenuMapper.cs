using Application.Menus.Commands;
using Application.Menus.DTOs;
using Domain.Entities;

namespace Application.____MENUS____.Mappers;

public static class MenuMapper
{
    public static Menu ToEntity(this MenuCreateCommand createCommand)
    {
        return new Menu
        {
            Description = createCommand.Description,
            EndTime = createCommand.EndTime,
            StartTime = createCommand.StartTime,
            Title = createCommand.Title
        };
    }


    public static List<MenuGetDto> ToDto(this IEnumerable<Menu> menus)
    {
        return menus.Select(m => new MenuGetDto
        {
            Id = m.Id,
            Description = m.Description,
            EndTime = m.EndTime,
            StartTime = m.StartTime,
            Title = m.Title
        }).ToList();
    }

    public static void MapFrom(this MenuUpdateCommand updateCommand, Menu menu)
    {
        updateCommand.Title = menu.Title;
        updateCommand.Description = menu.Description;
        updateCommand.StartTime = menu.StartTime;
        updateCommand.EndTime = menu.EndTime;
    }
}