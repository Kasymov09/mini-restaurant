using Application.____MEALS____.Commands;
using Application.Interfaces;
using ValidationResult = Application.Common.Validations.ValidationResult;

namespace Application.Meals.Validators;

public class UpdateMealValidator : IValidator<MealUpdateCommand>
{
    public ValidationResult Validate(MealUpdateCommand item)
    {
        var result = new ValidationResult();
        
        if(string.IsNullOrWhiteSpace(item.Name))
            result.AddError("Name is required");
        
        if(item.Name.Length > 100)
            result.AddError("Name is too long");
        
        if(item.Description.Length > 500)
            result.AddError("Description is too long");
        
        if(item.Price < 0)
            result.AddError("Price cannot be negative");
        
        return result;
    }
}