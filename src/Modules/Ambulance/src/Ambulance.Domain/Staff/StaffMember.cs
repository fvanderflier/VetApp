using BuildingBlocks.Domain.SeedWork;

namespace Ambulance.Domain.Staff;

public class StaffMember : Entity, IAggregateRoot
{
    private StaffMember()
    {
        
    }

    public StaffMember(Guid id, string name, string email)
    {
        Id = new (id);
        Name = name;
        Email = email;
    }

    public StaffMemberId Id { get; } = null!;

    public string Name { get; } = null!;

    public string Email { get; } = null!;
}