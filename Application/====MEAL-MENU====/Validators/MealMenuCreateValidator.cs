using Application.____MEAL_MENU____.Commands;
using Application.Interfaces;
using ValidationResult = Application.Common.Validations.ValidationResult;

namespace Application.____MEAL_MENU____.Validators;

public class MealMenuCreateValidator : IValidator<MealMenuCreateCommand>
{
    public ValidationResult Validate(MealMenuCreateCommand item)
    {
        var result = new ValidationResult();
        
        if (item.MealId <= 0)
            result.AddError("MealId is required and cannot be less than zero");
        
        if (item.MenuId <= 0)
            result.AddError("MenuId is required and cannot be less than zero");
        
        return result;
    }
}