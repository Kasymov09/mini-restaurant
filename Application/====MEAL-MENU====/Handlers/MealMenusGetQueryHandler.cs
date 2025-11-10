using Application.____MEAL_MENU____.DTOs;
using Application.____MEAL_MENU____.Mappers;
using Application.____MEAL_MENU____.Queries;
using Application.Common.Results;
using Application.Interfaces;
using Domain.Interfaces;

namespace Application.____MEAL_MENU____.Handlers;

public class MealMenusGetQueryHandler(IMealMenuRepository repository)
    : ICommandHandler<MealMenuGetQuery, Result<List<MealMenuGetDto>>>
{
    public async Task<Result<List<MealMenuGetDto>>> HandleAsync(MealMenuGetQuery command)
    {
        var mealMenus = await repository.GetMealMenusAsync();

        var items = mealMenus.ToDto();

        return Result<List<MealMenuGetDto>>.Ok(items);
    }
}