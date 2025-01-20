using BuildingBlocks.Application.Events;
using BuildingBlocks.Domain.SeedWork;

using MediatR;

using Microsoft.EntityFrameworkCore;

using UserAccess.Domain;
using UserAccess.Infrastructure.Domain.Users;

namespace UserAccess.Infrastructure.Data;

public class UserAccessDbContext(DbContextOptions<UserAccessDbContext> options, IMediator mediator) : DbContext(options)
{
    public DbSet<User> Users { get; set; } = default!;
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfiguration(new UserEntityTypeConfiguration());
    }

    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
         var count = await base.SaveChangesAsync(cancellationToken);
         
         var domainEventEntities = ChangeTracker.Entries<Entity>()
             .Select(po => po.Entity)
             .Where(po => po.DomainEvents.Any())
             .SelectMany(po => po.DomainEvents)
             .ToArray();

         foreach (var domainEvent in domainEventEntities)
         {
             var @event = GetNotificationEvent(domainEvent);
             await mediator.Publish(@event, cancellationToken);
         }
         
         return count;
    }
    
    private INotification GetNotificationEvent(IDomainEvent @event)
    {
        var eventType = @event.GetType();

        var notification =
            Activator.CreateInstance(typeof(DomainEventNotification<>).MakeGenericType(eventType), @event) as
                INotification;

        return notification!;
    }
}