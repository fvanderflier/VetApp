using Ambulance.Application.UseCases.Contracts;
using Ambulance.Infrastructure.Data;

using BuildingBlocks.Infrastructure.EFCore;

using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Ambulance.Infrastructure;

public static class ModuleExtensions
{
    public static IServiceCollection AddInfrastructureServices(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddStronglyTypedIdDbContext<AmbulanceDbContext>(
            configuration.GetConnectionString("DefaultConnection")!);
        
        services.AddScoped<IAmbulanceDbContext>(provider => provider.GetRequiredService<AmbulanceDbContext>());

        
        return services;
    }
}