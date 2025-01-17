namespace UserAccess.Application.UseCases.CreateUser;

public class CreateUserDto
{
    public Guid Id { get; set; }
    public required string Email { get; set; }
}