using Application.Common.Results;
using Application.Interfaces;

namespace Application.____MEAL_MENU____.Commands;

public class MealMenuDeleteCommand(int mealId, int menuId) : ICommand<Result<string>>
{
    public int MealId { get; set; } = mealId;
    public int MenuId { get; set; } = menuId;
}