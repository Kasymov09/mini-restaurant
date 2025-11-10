using Application.Common.Results;
using Application.Interfaces;

namespace Application.Menus.Commands;

public class MenuDeleteCommand(int id) : ICommand<Result<string>>
{
    public int Id { get; set; } = id;
}