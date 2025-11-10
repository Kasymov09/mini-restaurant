using Application.____MEAL_MENU____.Commands;
using Application.____MEAL_MENU____.DTOs;
using Application.____MEAL_MENU____.Queries;
using Application.____MEALS____.DTOs;
using Application.Common.Results;
using Application.Interfaces;
using Application.Menus.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers.MealMenuController.Admin;

[ApiController]
[Route("api/meal-menus")]
[Authorize(Roles = "Admin")]
public class MealMenusController(
    ICommandHandler<MealMenuGetQuery, Result<List<MealMenuGetDto>>> getHandler,
    ICommandHandler<MealMenuCreateCommand, Result<string>> createHandler,
    ICommandHandler<MealMenuDeleteCommand, Result<string>> deleteHandler,
    ICommandHandler<MealsByMenuIdQuery, Result<List<MealGetDto>>> mealsByMenuHandler,
    ICommandHandler<MenusByMealIdQuery, Result<List<MenuGetDto>>> menusByMealHandler)
    : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> CreateAsync(MealMenuCreateCommand command)
    {
        var result = await createHandler.HandleAsync(command);
        if (!result.IsSuccess) return HandleError(result);
        return Created("", result.Message);
    }

    [HttpDelete]
    public async Task<IActionResult> DeleteAsync([FromQuery] int mealId, [FromQuery] int menuId)
    {
        var result = await deleteHandler.HandleAsync(new MealMenuDeleteCommand(mealId, menuId));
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
