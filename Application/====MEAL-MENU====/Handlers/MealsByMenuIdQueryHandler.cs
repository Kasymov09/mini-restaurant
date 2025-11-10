using Application.____MEAL_MENU____.Commands;
using Application.____MEAL_MENU____.Queries;
using Application.____MEAL_MENU____.Validators;
using Application.____MEALS____.DTOs;
using Application.Common.Results;
using Application.Interfaces;
using Application.Meals.Mappers;
using Domain.Interfaces;

namespace Application.____MEAL_MENU____.Handlers;

public class MealsByMenuIdQueryHandler(
    IMealMenuRepository repository,
    IValidator<MealsByMenuIdQuery> validator)
    : ICommandHandler<MealsByMenuIdQuery, Result<List<MealGetDto>>>
{
    public async Task<Result<List<MealGetDto>>> HandleAsync(MealsByMenuIdQuery query)
    {
        var validationResult = validator.Validate(query);
        if (!validationResult.IsValid)
        {
            var errors = string.Join("; ", validationResult.Errors.Select(e => e));
            return Result<List<MealGetDto>>.Fail(errors, ErrorType.Validation);
        }
        
        var meals = await repository.GetMealsByMenuIdAsync(query.MenuId);
        var dtos = meals.ToDto();
        return Result<List<MealGetDto>>.Ok(dtos);
    }
}