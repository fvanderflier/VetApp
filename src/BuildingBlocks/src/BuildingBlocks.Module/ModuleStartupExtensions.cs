using BuildingBlocks.Infrastructure.EFCore;

using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;

namespace BuildingBlocks.Module;

public static class ModuleStartupExtensions
{
    public static IApplicationBuilder UseMigration<TContext>(this IApplicationBuilder app)
        where TContext : DbContext
    {
        DatabaseHelpers.MigrateDatabaseAsync<TContext>(app.ApplicationServices).GetAwaiter().GetResult();

        DatabaseHelpers.SeedDataAsync(app.ApplicationServices).GetAwaiter().GetResult();

        return app;
    }
}