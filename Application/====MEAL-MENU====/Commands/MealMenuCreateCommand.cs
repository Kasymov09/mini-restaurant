using Application.Common.Results;
using Application.Interfaces;

namespace Application.____MEAL_MENU____.Commands;

public class MealMenuCreateCommand : ICommand<Result<string>>
{
    public int MenuId { get; set; }
    public int MealId { get; set; }
}