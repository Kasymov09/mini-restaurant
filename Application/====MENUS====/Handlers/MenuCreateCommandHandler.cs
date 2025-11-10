using Application.____MENUS____.Mappers;
using Application.Common.Results;
using Application.Interfaces;
using Application.Menus.Commands;
using Domain.Interfaces;

namespace Application.Menus.Handlers;

public class MenuCreateCommandHandler(
    IMenuRepository menuRepository,
    IUnitOfWork unitOfWork,
    IValidator<MenuCreateCommand> validator) : ICommandHandler<MenuCreateCommand, Result<string>>
{
    public async Task<Result<string>> HandleAsync(MenuCreateCommand command)
    {
        var validationResult = validator.Validate(command);
        if (!validationResult.IsValid)
        {
            var errors = string.Join("; ", validationResult.Errors.Select(e => e));
            return Result<string>.Fail(errors, ErrorType.Validation);
        }

        var menu = command.ToEntity();

        await menuRepository.CreateMenuAsync(menu);
        await unitOfWork.SaveChangesAsync();
        
        return Result<string>.Ok(null, "Menu created successfully");
    }
}