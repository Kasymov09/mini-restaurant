using Application.Common.Results;
using Application.Interfaces;

namespace Application.____MEALS____.Commands;

public class MealCreateCommand : ICommand<Result<string>>
{
    public string Name { get; set; } = null!;
    public string Description { get; set; } = null!;
    public decimal Price { get; set; }

}