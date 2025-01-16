namespace BuildingBlocks.Domain.SeedWork;

public record BaseDomainEvent : IDomainEvent
{
    public Guid Id => Guid.NewGuid();
    public DateTimeOffset OccurredOn => DateTimeOffset.Now;
}