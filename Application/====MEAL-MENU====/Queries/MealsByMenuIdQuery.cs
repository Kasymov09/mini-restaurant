using Application.____MEALS____.DTOs;
using Application.Common.Results;
using Application.Interfaces;

namespace Application.____MEAL_MENU____.Queries;

public class MealsByMenuIdQuery(int menuId) : ICommand<Result<List<MealGetDto>>>
{
    public int MenuId { get; set; } = menuId;
}