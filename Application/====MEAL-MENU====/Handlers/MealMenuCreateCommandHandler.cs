using Application.____MEAL_MENU____.Commands;
using Application.____MEAL_MENU____.Mappers;
using Application.Common.Results;
using Application.Interfaces;
using Domain.Interfaces;

namespace Application.____MEAL_MENU____.Handlers;

public class MealMenuCreateCommandHandler(
    IMealMenuRepository repository,
    IUnitOfWork unitOfWork,
    IValidator<MealMenuCreateCommand> validator)
    : ICommandHandler<MealMenuCreateCommand, Result<string>>
{
    public async Task<Result<string>> HandleAsync(MealMenuCreateCommand command)
    {
        var validationResult = validator.Validate(command);
        if (!validationResult.IsValid)
        {
            var errors = string.Join("; ", validationResult.Errors.Select(e => e));
            return Result<string>.Fail(errors, ErrorType.Validation);
        }

        var exists = await repository.ExistsAsync(command.MenuId, command.MealId);
        if (exists)
            return Result<string>.Fail("The connection already exists", ErrorType.Conflict);

        var entity = command.ToEntity();

        await repository.AddAsync(entity);
        await unitOfWork.SaveChangesAsync();

        return Result<string>.Ok(null, "MealMenu created successfully");
    }
}