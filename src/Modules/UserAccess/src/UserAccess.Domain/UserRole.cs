using BuildingBlocks.Domain.SeedWork;

namespace UserAccess.Domain;

public class UserRole : ValueObject
{
    public static UserRole StaffMember => new UserRole(nameof(StaffMember));

    public static UserRole Administrator => new UserRole(nameof(Administrator));

    public string Value { get; }

    private UserRole(string value)
    {
        this.Value = value;
    }
}