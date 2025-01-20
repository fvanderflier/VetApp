using System.Reflection;

using BuildingBlocks.Application.Behaviors;

using MediatR;

using Microsoft.Extensions.DependencyInjection;

namespace BuildingBlocks.Application.Mediation;

public static class Extensions
{
    public static IServiceCollection AddMediatRForAssembly(this IServiceCollection services, params Assembly [] assemblies)
    {
        services.AddMediatR(cfg => cfg.RegisterServicesFromAssemblies(assemblies));
        
        services.AddScoped(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));
        services.AddScoped(typeof(IPipelineBehavior<,>), typeof(LoggingBehavior<,>));
        // services.AddScoped(typeof(IPipelineBehavior<,>), typeof(CachingBehavior<,>));

        return services;
    }
}