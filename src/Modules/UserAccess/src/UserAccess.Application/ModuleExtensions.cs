using System.Reflection;

using BuildingBlocks.Application.Mediation;

using FluentValidation;

using Microsoft.Extensions.DependencyInjection;

namespace UserAccess.Application;

public static class ModuleExtensions
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddMediatRForAssembly(Assembly.GetExecutingAssembly());
        services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());
        
        return services;
    }
}