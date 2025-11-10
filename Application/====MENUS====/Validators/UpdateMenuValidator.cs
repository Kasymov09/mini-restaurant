using Application.Interfaces;
using Application.Menus.Commands;
using ValidationResult = Application.Common.Validations.ValidationResult;

namespace Application.Menus.Validators;

public class UpdateMenuValidator :  IValidator<MenuUpdateCommand>
{
    public ValidationResult Validate(MenuUpdateCommand item)
    {
        var result = new ValidationResult();
        
        if (string.IsNullOrWhiteSpace(item.Title))
            result.AddError("Title is required");
        
        if(item.Title.Length > 100)
            result.AddError("Title is too long");
        
        if(item.Description?.Length > 500)
            result.AddError("Description is too long");
        
        
        if(item.StartTime > item.EndTime)
            result.AddError("End time cannot be earlier than start time");
        
        return result;
    }
}