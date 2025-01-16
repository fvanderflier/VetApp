using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace BuildingBlocks.Infrastructure.EFCore;

public static class Extensions
{
    /// <summary>
    /// Adds a strongly typed ID-enabled DbContext to the dependency injection container.
    /// </summary>
    /// <typeparam name="TDbContext">The type of the DbContext to configure.</typeparam>
    /// <param name="services">The <see cref="IServiceCollection"/> to add the DbContext to.</param>
    /// <param name="connectionString">The connection string for the database.</param>
    /// <returns>The updated <see cref="IServiceCollection"/> for chaining further configuration.</returns>
    /// <remarks>
    /// This extension method configures the specified DbContext type to work with strongly typed IDs by replacing
    /// the default <see cref="IValueConverterSelector"/> with a custom implementation, <see cref="StronglyTypedIdValueConverterSelector"/>.
    /// 
    /// This method also configures the DbContext to use SQL Server as the database provider.
    /// </remarks>
    /// <seealso cref="DbContext"/>
    /// <seealso cref="IValueConverterSelector"/>
    /// <seealso cref="StronglyTypedIdValueConverterSelector"/>
    public static IServiceCollection AddStronglyTypedIdDbContext<TDbContext>(this IServiceCollection services, string connectionString)
        where TDbContext: DbContext
    {
        ArgumentException.ThrowIfNullOrEmpty(connectionString);
        
        return services.AddDbContext<TDbContext>(
            opts => 
                opts.ReplaceService<IValueConverterSelector, StronglyTypedIdValueConverterSelector>()
                    .UseSqlServer(connectionString)
        );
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



}