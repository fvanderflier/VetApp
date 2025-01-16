using System.Net.Http.Headers;

using BuildingBlocks.Domain.SeedWork;

using UserAccess.Domain.Events;

namespace UserAccess.Domain;

public class User : Entity, IAggregateRoot
{
    public UserId Id { get; private set; }

    public string Login { get; }

    public string Password { get; }
    
    public string Email { get; }

    public bool IsActive { get; }

    public string FirstName { get; }

    public string LastName { get; }

    public string Name { get; }

    public List<UserRole> Roles { get; }

    private User()
    {
        // Only for EF.
    }

    public static User CreateAdmin(
        string login,
        string password,
        string email,
        string firstName,
        string lastName,
        string name)
    {
        return new User(
            Guid.NewGuid(),
            login,
            password,
            email,
            firstName,
            lastName,
            name,
            UserRole.Administrator);
    }

    public static User CreateUser(
        Guid userId,
        string login,
        string password,
        string email,
        string firstName,
        string lastName)
    {
        return new User(
            userId,
            login,
            password,
            email,
            firstName,
            lastName,
            $"{firstName} {lastName}",
            UserRole.StaffMember);
    }

    private User(
        Guid id,
        string login,
        string password,
        string email,
        string firstName,
        string lastName,
        string name,
        UserRole role)
    {
        this.Id = new UserId(id);
        Login = login;
        Password = password;
        Email = email;
        FirstName = firstName;
        LastName = lastName;
        Name = name;

        IsActive = true;

        Roles = [role];

        this.AddDomainEvent(new UserCreatedDomainEvent(Id));
    }

  
}