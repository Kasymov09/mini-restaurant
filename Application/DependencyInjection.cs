using Application.____MEAL_MENU____.Commands;
using Application.____MEAL_MENU____.DTOs;
using Application.____MEAL_MENU____.Handlers;
using Application.____MEAL_MENU____.Queries;
using Application.____MEAL_MENU____.Validators;
using Application.____MEALS____.Commands;
using Application.____MEALS____.DTOs;
using Application.____MEALS____.Handlers;
using Application.Auth.Commands;
using Application.Auth.Handlers;
using Application.Auth.Validators;
using Application.Common.Results;
using Application.Interfaces;

// MEAL
using Application.Meals.Handlers;
using Application.Meals.Queries;
using Application.Meals.Validators;

// MENU
using Application.Menus.Commands;
using Application.Menus.Handlers;
using Application.Menus.Queries;
using Application.Menus.DTOs;
using Application.Menus.Validators;

using Microsoft.Extensions.DependencyInjection;

namespace Application;

public static class DependencyInjection
{
    public static void AddApplicationServices(this IServiceCollection services)
    {
        //  MEAL — Command Handlers
        services.AddScoped<ICommandHandler<MealCreateCommand, Result<string>>, MealCreateCommandHandler>();
        services.AddScoped<ICommandHandler<MealUpdateCommand, Result<string>>, MealUpdateCommandHandler>();
        services.AddScoped<ICommandHandler<MealDeleteCommand, Result<string>>, MealDeleteCommandHandler>();

        //  MEAL — Query Handlers
        services.AddScoped<ICommandHandler<MealsGetQuery, Result<List<MealGetDto>>>, MealsGetQueryHandler>();

        // MEAL — Validators
        services.AddScoped<IValidator<MealCreateCommand>, CreateMealValidator>();
        services.AddScoped<IValidator<MealUpdateCommand>, UpdateMealValidator>();

        // MENU — Command Handlers
        services.AddScoped<ICommandHandler<MenuCreateCommand, Result<string>>, MenuCreateCommandHandler>();
        services.AddScoped<ICommandHandler<MenuUpdateCommand, Result<string>>, MenuUpdateCommandHandler>();
        services.AddScoped<ICommandHandler<MenuDeleteCommand, Result<string>>, MenuDeleteCommandHandler>();

        // MENU — Query Handlers
        services.AddScoped<ICommandHandler<MenusGetQuery, Result<List<MenuGetDto>>>, MenusGetQueryHandler>();

        // MENU — Validators
        services.AddScoped<IValidator<MenuCreateCommand>, CreateMenuValidator>();
        services.AddScoped<IValidator<MenuUpdateCommand>, UpdateMenuValidator>();

        // MEAL-MENU — Command Handlers
        services.AddScoped<ICommandHandler<MealMenuCreateCommand, Result<string>>, MealMenuCreateCommandHandler>();
        services.AddScoped<ICommandHandler<MealMenuDeleteCommand, Result<string>>, MealMenuDeleteCommandHandler>();

        // MEAL-MENU — Query Handlers
        services.AddScoped<ICommandHandler<MealMenuGetQuery, Result<List<MealMenuGetDto>>>, MealMenusGetQueryHandler>();
        services.AddScoped<ICommandHandler<MealsByMenuIdQuery, Result<List<MealGetDto>>>, MealsByMenuIdQueryHandler>();
        services.AddScoped<ICommandHandler<MenusByMealIdQuery, Result<List<MenuGetDto>>>, MenusByMealIdQueryHandler>();

        // MEAL-MENU — Validators
        services.AddScoped<IValidator<MealMenuCreateCommand>, MealMenuCreateValidator>();
        services.AddScoped<IValidator<MealsByMenuIdQuery>, MealsByMenuIdValidator>();
        services.AddScoped<IValidator<MenusByMealIdQuery>, MenusByMealIdValidator>();
        
        
        //Login + Register
        services.AddScoped<ICommandHandler<LoginCommand, Result<string>>, LoginCommandHandler>();
        services.AddScoped<ICommandHandler<RegisterCommand, Result<string>>, RegisterCommandHandler>();
        
        // Login + Register - Validators
        services.AddScoped<IValidator<LoginCommand>, LoginValidator>();
        services.AddScoped<IValidator<RegisterCommand>, RegisterValidator>();

    }
}
