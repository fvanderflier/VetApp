using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace BuildingBlocks.Infrastructure.EFCore;

public static class Extensions
{
      public static IApplicationBuilder UseMigration<TContext>(this IApplicationBuilder app)
        where TContext : DbContext
    {
        MigrateDatabaseAsync<TContext>(app.ApplicationServices).GetAwaiter().GetResult();

        SeedDataAsync(app.ApplicationServices).GetAwaiter().GetResult();

        return app;
    }


    // // ref: https://github.com/pdevito3/MessageBusTestingInMemHarness/blob/main/RecipeManagement/src/RecipeManagement/Databases/RecipesDbContext.cs
    // public static void FilterSoftDeletedProperties(this ModelBuilder modelBuilder)
    // {
    //     Expression<Func<IAggregate, bool>> filterExpr = e => !e.IsDeleted;
    //     foreach (var mutableEntityType in modelBuilder.Model.GetEntityTypes()
    //                  .Where(m => m.ClrType.IsAssignableTo(typeof(IEntity))))
    //     {
    //         // modify expression to handle correct child type
    //         var parameter = Expression.Parameter(mutableEntityType.ClrType);
    //         var body = ReplacingExpressionVisitor
    //             .Replace(filterExpr.Parameters.First(), parameter, filterExpr.Body);
    //         var lambdaExpression = Expression.Lambda(body, parameter);
    //
    //         // set filter
    //         mutableEntityType.SetQueryFilter(lambdaExpression);
    //     }
    // }



    private static async Task MigrateDatabaseAsync<TContext>(IServiceProvider serviceProvider)
        where TContext : DbContext
    {
        await using var scope = serviceProvider.CreateAsyncScope();
        var context = scope.ServiceProvider.GetRequiredService<TContext>();
        var logger = scope.ServiceProvider.GetRequiredService<ILogger<TContext>>();

        var pendingMigrations = await context.Database.GetPendingMigrationsAsync();

        if (pendingMigrations.Any())
        {
            logger.LogInformation("Applying {Count} pending migrations...", pendingMigrations.Count());

            await context.Database.MigrateAsync();
            logger.LogInformation("Migrations applied successfully.");
        }
    }

    private static async Task SeedDataAsync(IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var seeders = scope.ServiceProvider.GetServices<IDataSeeder>();
        foreach (var seeder in seeders)
        {
            await seeder.SeedAllAsync();
        }
    }
}