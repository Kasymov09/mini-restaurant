using Application.Interfaces;
using Domain.Interfaces;
using Infrastructure.Auth;
using Infrastructure.Persistence.Repositories;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Infrastructure;

public static class DependencyInjection
{
    public static void AddRepositories(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IMealRepository, MealRepository>();
        services.AddScoped<IMenuRepository, MenuRepository>();
        services.AddScoped<IMealMenuRepository, MealMenuRepository>();
        services.AddScoped<IJwtTokenGenerator, JwtTokenGenerator>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.Configure<JwtSettings>(configuration.GetSection("JwtSettings"));
    }
}