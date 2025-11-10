using Application.____MEALS____.DTOs;
using Application.Common.Results;
using Application.Interfaces;
using Application.Meals.Mappers;
using Application.Meals.Queries;
using Domain.Interfaces;

namespace Application.____MEALS____.Handlers;

public class MealsGetQueryHandler(IMealRepository mealRepository) 
    : ICommandHandler<MealsGetQuery, Result<List<MealGetDto>>>
{
    public async Task<Result<List<MealGetDto>>> HandleAsync(MealsGetQuery command)
    {
        var meals =  await mealRepository.GetMealsAsync();
        
        var items = meals.ToDto();
        
        return Result<List<MealGetDto>>.Ok(items);
    }
}