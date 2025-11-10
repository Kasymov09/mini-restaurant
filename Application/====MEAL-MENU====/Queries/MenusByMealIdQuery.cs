using Application.Common.Results;
using Application.Interfaces;
using Application.Menus.DTOs;

namespace Application.____MEAL_MENU____.Queries;

public class MenusByMealIdQuery(int mealId) : ICommand<Result<List<MenuGetDto>>>
{
    public int MealId { get; set; } = mealId;
}