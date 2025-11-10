using Application.____MEAL_MENU____.Queries;
using Application.Interfaces;
using ValidationResult = Application.Common.Validations.ValidationResult;

namespace Application.____MEAL_MENU____.Validators;

public class MenusByMealIdValidator : IValidator<MenusByMealIdQuery>
{
    public ValidationResult Validate(MenusByMealIdQuery item)
    {
        var result = new ValidationResult();
        
        if (item.MealId <= 0)
            result.AddError("MealId is required and cannot be less than zero");
        
        return result;
    }
}