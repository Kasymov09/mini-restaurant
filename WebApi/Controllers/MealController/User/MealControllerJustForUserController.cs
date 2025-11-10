using Application.____MEALS____.DTOs;
using Application.Common.Results;
using Application.Interfaces;
using Application.Meals.Queries;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers.MealController.User;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class MealControllerJustForUserController(
    ICommandHandler<MealsGetQuery, Result<List<MealGetDto>>> getHandler)
        :ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAllAsync()
    {
        var result = await getHandler.HandleAsync(new MealsGetQuery());
        if (!result.IsSuccess) return HandleError(result);
        return Ok(result.Data);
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