using Application.____MEAL_MENU____.Commands;
using Application.____MEAL_MENU____.DTOs;
using Domain.Entities;

namespace Application.____MEAL_MENU____.Mappers;

public static class MealMenuMappers
{
    public static MealMenu ToEntity(this MealMenuCreateCommand createCommand)
    {
        return new MealMenu
        {
            MealId = createCommand.MealId,
            MenuId = createCommand.MenuId
        };
    }

    public static List<MealMenuGetDto> ToDto(this IEnumerable<MealMenu> mealMenus)
    {
        return mealMenus.Select(mm => new MealMenuGetDto
        {
            MealId = mm.MealId,
            MenuId = mm.MenuId
        }).ToList();
    }
}