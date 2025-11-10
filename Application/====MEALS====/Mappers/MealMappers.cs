using Application.____MEALS____.Commands;
using Application.____MEALS____.DTOs;
using Domain.Entities;

namespace Application.Meals.Mappers;

public static class MealMappers
{
    public static Meal ToEntity(this MealCreateCommand createCommand)
    {
        return new Meal
        {
            Name = createCommand.Name,
            Description = createCommand.Description,
            Price = createCommand.Price
        };
    }


    public static List<MealGetDto> ToDto(this IEnumerable<Meal> meals)
    {
        return meals.Select(m => new MealGetDto
        {
            Id = m.Id,
            Name = m.Name,
            Description = m.Description,
            Price = m.Price
        }).ToList();
    }

    public static void MapFrom(this MealUpdateCommand updateCommand, Meal meal)
    {
        updateCommand.Name = meal.Name;
        updateCommand.Description = meal.Description;
        updateCommand.Price = meal.Price;
    }
}