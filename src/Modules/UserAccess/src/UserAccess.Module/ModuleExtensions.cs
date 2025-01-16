using BuildingBlocks.Module;

using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

using UserAccess.Application;
using UserAccess.Infrastructure;
using UserAccess.Infrastructure.Data;

namespace UserAccess.Module;

public static class ModuleExtensions
{
    public static IServiceCollection AddUserAccessModule(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddApplicationServices();

        services.AddInfrastructureServices(configuration);
        
        return services;
    }

    public static IApplicationBuilder UseUserAccessModule(this IApplicationBuilder app, IHostEnvironment env)
    {
        if (env.IsDevelopment())
        {
            app.UseMigration<UserAccessDbContext>();
        }
        return app;
    }

}