namespace UserAccess.Contracts;

public record UserCreated
{
    public Guid UserId { get; set; }
    
    public required string FirstName { get; set; }
    
    public required string LastName { get; set; }

    public required string Email { get; set; }
}