using BuildingBlocks.Infrastructure.EFCore;
using BuildingBlocks.Infrastructure.MassTransit;

using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

using UserAccess.Application.Contracts;
using UserAccess.Infrastructure.Data;
using UserAccess.Infrastructure.Data.Seed;
using UserAccess.Infrastructure.Domain.Users;

namespace UserAccess.Infrastructure;

public static class ModuleExtensions
{
    public static IServiceCollection AddInfrastructureServices(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddScoped<IPasswordManager, PasswordManager>();
        services.AddScoped<ITokenManager, TokenManager>();
        services.AddScoped<IDataSeeder, UserAccessDataSeeder>();

        services.AddStronglyTypedIdDbContext<UserAccessDbContext>(
            configuration.GetConnectionString("DefaultConnection")!);
        
        services.AddTransient<IUserRepository, UserRepository>();

        services.AddMassTransitForModule();
        
        return services;
    }
}