using Application.____MEALS____.Commands;
using Application.Common.Results;
using Application.Interfaces;
using Domain.Interfaces;

namespace Application.____MEALS____.Handlers;

public class MealDeleteCommandHandler(
    IMealRepository  mealRepository,
    IUnitOfWork  unitOfWork) 
    : ICommandHandler<MealDeleteCommand, Result<string>>
{
    public async Task<Result<string>> HandleAsync(MealDeleteCommand command)
    {
        var meal = await mealRepository.GetMealAsync(command.Id);
        
        if (meal == null)
            return Result<string>.Fail("Meal not found", ErrorType.NotFound);
        
        await mealRepository.DeleteMealAsync(meal);
        await unitOfWork.SaveChangesAsync();
        
        return Result<string>.Ok(null, "Meal deleted successfully");
    }
}