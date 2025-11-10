using Application.Common.Results;
using Application.Interfaces;
using Application.Menus.Commands;
using Domain.Interfaces;

namespace Application.Menus.Handlers;

public class MenuDeleteCommandHandler(
    IMenuRepository menuRepository, IUnitOfWork unitOfWork) : ICommandHandler<MenuDeleteCommand, Result<string>>
{
    public async Task<Result<string>> HandleAsync(MenuDeleteCommand command)
    {
        var menu = await menuRepository.GetMenuAsync(command.Id);
        if (menu == null)
            return Result<string>.Fail("Menu not found", ErrorType.NotFound);

        await menuRepository.DeleteMenuAsync(menu);
        await unitOfWork.SaveChangesAsync();
        
        return Result<string>.Ok(null, "Menu deleted successfully");
    }
}