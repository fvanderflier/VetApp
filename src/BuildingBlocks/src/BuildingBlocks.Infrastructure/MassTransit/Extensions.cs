using System.Reflection;

using MassTransit;
using MassTransit.Configuration;

using Microsoft.Extensions.DependencyInjection;

namespace BuildingBlocks.Infrastructure.MassTransit;

public static class Extensions
{
    public static IServiceCollection AddMassTransitConsumersForAssembly(
        this IServiceCollection services,
        Assembly assembly)
    {
        var consumerTypes = assembly.GetTypes().Where(t => t.IsAssignableTo(typeof(IConsumer)));

        var registerConsumer = typeof(DependencyInjectionConsumerRegistrationExtensions)
            .GetMethods(BindingFlags.Public | BindingFlags.Static)
            .Single(m =>
                m.Name == "RegisterConsumer" &&
                m.GetGenericArguments().Length == 1 &&
                m.GetParameters().Length == 1);

        foreach (var consumerType in consumerTypes)
        {
            registerConsumer.MakeGenericMethod(consumerType).Invoke(services, [services]);
        }

        return services;
    }
}