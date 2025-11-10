using Application.____MEAL_MENU____.DTOs;
using Application.____MEAL_MENU____.Queries;
using Application.____MEALS____.DTOs;
using Application.Common.Results;
using Application.Interfaces;
using Application.Menus.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers.MealMenuController.User;
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class MealMenuJustForUserController(
    ICommandHandler<MealMenuGetQuery, Result<List<MealMenuGetDto>>> getHandler,
    ICommandHandler<MealsByMenuIdQuery, Result<List<MealGetDto>>> mealsByMenuHandler,
    ICommandHandler<MenusByMealIdQuery, Result<List<MenuGetDto>>> menusByMealHandler)
    : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAllAsync()
    {
        var result = await getHandler.HandleAsync(new MealMenuGetQuery());
        if (!result.IsSuccess) return HandleError(result);
        return Ok(result.Data);
    }
    
    [HttpGet("meals-by-menu/{menuId:int}")]
    public async Task<IActionResult> GetMealsByMenu(int menuId)
    {
        var result = await mealsByMenuHandler.HandleAsync(new MealsByMenuIdQuery(menuId));
        if (!result.IsSuccess) return HandleError(result);
        return Ok(result.Data);
    }

    [HttpGet("menus-by-meal/{mealId:int}")]
    public async Task<IActionResult> GetMenusByMeal(int mealId)
    {
        var result = await menusByMealHandler.HandleAsync(new MenusByMealIdQuery(mealId));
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