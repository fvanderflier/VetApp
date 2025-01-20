using System.Reflection;

using Ambulance.Application;
using Ambulance.Infrastructure;
using Ambulance.Infrastructure.Data;

using BuildingBlocks.Application.Mediation;
using BuildingBlocks.Infrastructure.MassTransit;
using BuildingBlocks.Module;

using FluentValidation;

using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace Ambulance.Module;

public static class ModuleExtensions
{
    public static IServiceCollection AddAmbulanceModule(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddMassTransitConsumersForAssembly(typeof(AmbulanceModuleRoot).Assembly);
        services.AddApplicationServices();
        services.AddInfrastructureServices(configuration);
        
        return services;
    }
    
    public static IApplicationBuilder UseAmbulanceModule(this IApplicationBuilder app, IHostEnvironment env)
    {
        if (env.IsDevelopment())
        {
            app.UseMigration<AmbulanceDbContext>();
        }
        
        return app;
    }
}