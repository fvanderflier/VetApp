namespace BuildingBlocks.SeedWork;

public interface IDomainEvent
{
    Guid Id { get; }

    DateTime OccurredOn { get; }
}