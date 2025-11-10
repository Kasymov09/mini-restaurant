using Application.____MEALS____.Commands;
using Application.Common.Results;
using Application.Interfaces;
using Application.Meals.Mappers;
using Domain.Interfaces;

namespace Application.Meals.Handlers;

public class MealUpdateCommandHandler(
    IMealRepository repository,
    IUnitOfWork unitOfWork,
    IValidator<MealUpdateCommand> validator) : ICommandHandler<MealUpdateCommand, Result<string>>
{
    public async Task<Result<string>> HandleAsync(MealUpdateCommand command)
    {
        var validationResult = validator.Validate(command);
        if (!validationResult.IsValid)
        {
            return Result<string>.Fail(string.Join(";", validationResult.Errors.Select(s => s)), ErrorType.Validation);
        }
        
        var meal = await repository.GetMealAsync(command.Id);
        if (meal == null)
            return Result<string>.Fail("Meal not found", ErrorType.NotFound);
        
        command.MapFrom(meal);
        
        await repository.UpdateMealAsync(meal);
        await unitOfWork.SaveChangesAsync();
        
        return Result<string>.Ok(null, "Meal updated successfully");
    }
}