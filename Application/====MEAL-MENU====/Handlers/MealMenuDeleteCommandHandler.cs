using Application.____MEAL_MENU____.Commands;
using Application.Common.Results;
using Application.Interfaces;
using Domain.Interfaces;

namespace Application.____MEAL_MENU____.Handlers;

public class MealMenuDeleteCommandHandler(
    IMealMenuRepository repository,
    IUnitOfWork unitOfWork)
    : ICommandHandler<MealMenuDeleteCommand, Result<string>>
{
    public async Task<Result<string>> HandleAsync(MealMenuDeleteCommand command)
    {
        var exists = await repository.GetMealMenuByIdAsync(command.MenuId, command.MealId);
        if (exists == null)
            return Result<string>.Fail("MealMenu link not found", ErrorType.NotFound);

        await repository.RemoveAsync(exists);
        await unitOfWork.SaveChangesAsync();

        return Result<string>.Ok(null, "Meal removed from menu successfully");
    }
}