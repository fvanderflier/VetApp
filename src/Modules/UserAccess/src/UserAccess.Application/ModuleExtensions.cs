using System.Reflection;

using BuildingBlocks.Application.Mediation;

using Microsoft.Extensions.DependencyInjection;

namespace UserAccess.Application;

public static class ModuleExtensions
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddMediatRForAssembly(Assembly.GetExecutingAssembly());
        return services;
    }
}