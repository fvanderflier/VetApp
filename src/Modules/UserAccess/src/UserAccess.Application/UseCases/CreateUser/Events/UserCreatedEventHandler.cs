using BuildingBlocks.Application.Events;
using MassTransit;
using MediatR;

using UserAccess.Contracts;
using UserAccess.Domain.Events;

namespace UserAccess.Application.UseCases.CreateUser.Events;

public sealed class UserCreatedEventHandler(IBus messageBus) : INotificationHandler<DomainEventNotification<UserCreatedDomainEvent>>
{
    public async Task Handle(DomainEventNotification<UserCreatedDomainEvent> notification,
        CancellationToken cancellationToken)
    {
        var @event = notification.DomainEvent;
        var eventMessage = new UserCreated()
        {
            FirstName = @event.FirstName, LastName = @event.LastName, UserId = @event.UserId.Value, Email = @event.Email
        };
        
        await messageBus.Publish(eventMessage, cancellationToken);
    }
}