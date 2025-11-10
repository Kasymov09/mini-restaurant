using System.Text.Json.Serialization;
using Application.Common.Results;
using Application.Interfaces;

namespace Application.____MEALS____.Commands;

public class MealUpdateCommand : ICommand<Result<string>>
{
    [JsonIgnore]
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public string Description { get; set; } = null!;
    public decimal Price { get; set; }
}