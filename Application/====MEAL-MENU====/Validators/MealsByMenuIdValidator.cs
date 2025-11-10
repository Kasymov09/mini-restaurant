using Application.____MEAL_MENU____.Queries;
using Application.Interfaces;
using ValidationResult = Application.Common.Validations.ValidationResult;

namespace Application.____MEAL_MENU____.Validators;

public class MealsByMenuIdValidator : IValidator<MealsByMenuIdQuery>
{
    public ValidationResult Validate(MealsByMenuIdQuery item)
    {
        var result = new ValidationResult();
        
        if (item.MenuId <= 0)
            result.AddError("Menu-Id is required and cannot be less than zero");
        
        return result;
    }
}