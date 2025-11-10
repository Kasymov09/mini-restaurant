using Application.____MENUS____.Mappers;
using Application.Common.Results;
using Application.Interfaces;
using Application.Menus.Commands;
using Domain.Interfaces;

namespace Application.Menus.Handlers;

public class MenuUpdateCommandHandler(
    IMenuRepository menuRepository,
    IUnitOfWork unitOfWork,
    IValidator<MenuUpdateCommand> validator) : ICommandHandler<MenuUpdateCommand, Result<string>>
{
    public async Task<Result<string>> HandleAsync(MenuUpdateCommand command)
    {
        var validationResult = validator.Validate(command);
        if (!validationResult.IsValid)
        {
            return Result<string>.Fail(string.Join(";", validationResult.Errors.Select(s => s)), ErrorType.Validation);
        }

        var menu = await menuRepository.GetMenuAsync(command.Id);
        if (menu == null)
            return Result<string>.Fail("Menu not found",  ErrorType.NotFound);
        
        command.MapFrom(menu);

        await menuRepository.UpdateMenuAsync(menu);
        await unitOfWork.SaveChangesAsync();
        
        return Result<string>.Ok(null, "Menu updated successfully");
    }
}