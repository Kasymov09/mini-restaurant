using System.Text.Json.Serialization;
using Application.Common.Results;
using Application.Interfaces;

namespace Application.Menus.Commands;

public class MenuUpdateCommand : ICommand<Result<string>>
{
    [JsonIgnore]
    public int Id { get; set; }
    public string Title { get; set; } = null!;
    public string? Description { get; set; } 
    public DateTime StartTime { get; set; }
    public DateTime EndTime { get; set; }
}