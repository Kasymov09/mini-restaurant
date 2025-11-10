using Application.____MEALS____.Commands;
using Application.Common.Results;
using Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers.MealController.Admin;

[ApiController]
[Route("api/meals")]
[Authorize(Roles = "Admin")]
public class MealsController(
    ICommandHandler<MealCreateCommand, Result<string>> createHandler,
    ICommandHandler<MealUpdateCommand, Result<string>> updateHandler,
    ICommandHandler<MealDeleteCommand, Result<string>> deleteHandler)
    : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> CreateAsync(MealCreateCommand command)
    {
        var result = await createHandler.HandleAsync(command);
        if (!result.IsSuccess) return HandleError(result);
        return Created("", result.Message);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateAsync(int id, MealUpdateCommand command)
    {
        command.Id = id;
        var result = await updateHandler.HandleAsync(command);
        if (!result.IsSuccess) return HandleError(result);
        return Ok(result.Message);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteAsync(int id)
    {
        var result = await deleteHandler.HandleAsync(new MealDeleteCommand(id));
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
