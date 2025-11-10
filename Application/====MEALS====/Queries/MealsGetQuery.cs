using Application.____MEALS____.DTOs;
using Application.Common.Results;
using Application.Interfaces;
using Domain.Entities;

namespace Application.Meals.Queries;

public class MealsGetQuery : ICommand<Result<List<MealGetDto>>>
{
    
}