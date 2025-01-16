namespace BuildingBlocks.Domain.SeedWork;

public interface IDomainEvent
{
    Guid Id { get; }

    DateTimeOffset OccurredOn { get; }
}