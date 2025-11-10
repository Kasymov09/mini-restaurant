using Application.Common.Results;
using Application.Interfaces;

namespace Application.Menus.Commands;

public class MenuCreateCommand : ICommand<Result<string>>
{
    public string Title { get; set; } = null!;
    public string? Description { get; set; } 
    public DateTime StartTime { get; set; }
    public DateTime EndTime { get; set; }
}