using Application.____MEAL_MENU____.Commands;
using Application.____MEAL_MENU____.Queries;
using Application.____MEALS____.DTOs;
using Application.____MENUS____.Mappers;
using Application.Common.Results;
using Application.Interfaces;
using Application.Menus.DTOs;
using Domain.Interfaces;

namespace Application.____MEAL_MENU____.Handlers;

public class MenusByMealIdQueryHandler(
    IMealMenuRepository repository,
    IValidator<MenusByMealIdQuery> validator)
    : ICommandHandler<MenusByMealIdQuery, Result<List<MenuGetDto>>>
{
    public async Task<Result<List<MenuGetDto>>> HandleAsync(MenusByMealIdQuery query)
    {
        var validationResult = validator.Validate(query);
        if (!validationResult.IsValid)
        {
            var errors = string.Join("; ", validationResult.Errors.Select(e => e));
            return Result<List<MenuGetDto>>.Fail(errors, ErrorType.Validation);
        }
        
        var menus = await repository.GetMenusByMealIdAsync(query.MealId);
        var dtos = menus.ToDto();
        return Result<List<MenuGetDto>>.Ok(dtos);
    }
}