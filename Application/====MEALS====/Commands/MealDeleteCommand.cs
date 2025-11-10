using Application.Common.Results;
using Application.Interfaces;

namespace Application.____MEALS____.Commands;

public class MealDeleteCommand(int id) : ICommand<Result<string>>
{
    public int Id { get; set; } = id;
}