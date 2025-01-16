using BuildingBlocks.Application.Mediation;
using BuildingBlocks.Infrastructure.EFCore;

using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using Microsoft.Extensions.Configuration;

using UserAccess.Application;
using UserAccess.Application.Contracts;
using UserAccess.Infrastructure;
using UserAccess.Infrastructure.Data;
using UserAccess.Infrastructure.Data.Seed;
using UserAccess.Infrastructure.Domain.Users;

namespace Microsoft.Extensions.DependencyInjection;

public static class UserAccessModuleExtensions
{
    public static IServiceCollection AddUserAccessModule(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddMediatRForAssembly(typeof(UserAccessRoot).Assembly);
        
        services.AddScoped<IPasswordManager, PasswordManager>();
        services.AddScoped<ITokenManager, TokenManager>();
        services.AddScoped<IDataSeeder, UserAccessDataSeeder>();


        services.AddDbContext<UserAccessDbContext>(
            opts => 
            opts.ReplaceService<IValueConverterSelector, StronglyTypedIdValueConverterSelector>()
                .UseSqlServer(configuration.GetConnectionString("DefaultConnection"))
        );
        
        services.AddTransient<IUserRepository, UserRepository>();
        
        return services;
    }

    public static IApplicationBuilder UseUserAccessModule(this IApplicationBuilder app)
    {
        app.UseMigration<UserAccessDbContext>();
        return app;
    }
    
    
}