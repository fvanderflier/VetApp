using BuildingBlocks.Domain.SeedWork;

using MediatR;

namespace BuildingBlocks.Application.Events;

public class DomainEventNotification<TDomainEvent> : IDomainEventNotification
    where TDomainEvent : IDomainEvent
{
    public TDomainEvent DomainEvent { get; }

    public DomainEventNotification(TDomainEvent domainEvent)
    {
        DomainEvent = domainEvent;
    }
}

public interface IDomainEventNotification : INotification;
