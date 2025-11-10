using Application.Common.Results;
using Application.Interfaces;
using Application.Menus.Commands;
using Application.Menus.DTOs;
using Application.Menus.Queries;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers.MenuController.Admin;

[ApiController]
[Route("api/menus")]
[Authorize(Roles = "Admin")]
public class MenuController(
    ICommandHandler<MenusGetQuery, Result<List<MenuGetDto>>> getHandler,
    ICommandHandler<MenuCreateCommand, Result<string>> createHandler,
    ICommandHandler<MenuUpdateCommand, Result<string>> updateHandler,
    ICommandHandler<MenuDeleteCommand, Result<string>> deleteHandler)
    : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> CreateAsync(MenuCreateCommand command)
    {
        var result = await createHandler.HandleAsync(command);
        if (!result.IsSuccess) return HandleError(result);
        return Created("", result.Message);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateAsync(int id, MenuUpdateCommand command)
    {
        command.Id = id;
        var result = await updateHandler.HandleAsync(command);
        if (!result.IsSuccess) return HandleError(result);
        return Ok(result.Message);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteAsync(int id)
    {
        var result = await deleteHandler.HandleAsync(new MenuDeleteCommand(id));
        if (!result.IsSuccess) return HandleError(result);
        return Ok(result.Message);
    }

    private IActionResult HandleError<T>(Result<T> result) => result.ErrorType switch
    {
        ErrorType.NotFound => NotFound(new { error = result.Message }),
        ErrorType.Validation => BadRequest(new { error = result.Message }),
        ErrorType.Conflict => Conflict(new { error = result.Message }),
        ErrorType.Internal => StatusCode(500, new { error = result.Message }),
        _ => StatusCode(500, new { error = result.Message ?? "Unhandled error" })
    };
}
