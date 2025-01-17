using BuildingBlocks.Domain.SeedWork;

namespace UserAccess.Domain.Events;

public record UserCreatedDomainEvent(UserId UserId, string FirstName, string LastName, string Email) : BaseDomainEvent;