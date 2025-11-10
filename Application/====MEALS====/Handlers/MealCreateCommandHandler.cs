using Application.____MEALS____.Commands;
using Application.Common.Results;
using Application.Interfaces;
using Application.Meals.Mappers;
using Domain.Interfaces;

namespace Application.____MEALS____.Handlers;

public class MealCreateCommandHandler(
    IMealRepository repository,
    IUnitOfWork unitOfWork,
    IValidator<MealCreateCommand> validator)
    : ICommandHandler<MealCreateCommand, Result<string>>
{
    public async Task<Result<string>> HandleAsync(MealCreateCommand command)
    {
        var validationResult = validator.Validate(command);
        if (!validationResult.IsValid)
        {
            var errors = string.Join("; ", validationResult.Errors.Select(e => e));
            return Result<string>.Fail(errors, ErrorType.Validation);
        }

        var meal = command.ToEntity();

        await repository.AddMealAsync(meal);
        await unitOfWork.SaveChangesAsync();

        return Result<string>.Ok(null, "Meal created successfully");
    }
}