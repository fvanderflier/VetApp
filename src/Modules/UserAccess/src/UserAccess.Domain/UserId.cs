using BuildingBlocks.Domain.SeedWork;

namespace UserAccess.Domain;

public class UserId(Guid value) : TypedIdValueBase(value);