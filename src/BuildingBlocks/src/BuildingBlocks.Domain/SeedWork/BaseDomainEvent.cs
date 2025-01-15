namespace BuildingBlocks.SeedWork;

public class BaseDomainEvent : IDomainEvent
{
    public Guid Id => Guid.NewGuid();

    public DateTimeOffset OccurredOn => DateTimeOffset.Now;
}