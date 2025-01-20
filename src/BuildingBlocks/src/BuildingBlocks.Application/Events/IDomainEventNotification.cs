using BuildingBlocks.Domain.SeedWork;

using MediatR;

namespace BuildingBlocks.Application.Events;

public class DomainEventNotification<TDomainEvent>(TDomainEvent domainEvent) : IDomainEventNotification
    where TDomainEvent : IDomainEvent
{
    public TDomainEvent DomainEvent { get; } = domainEvent;
}

public interface IDomainEventNotification : INotification;
