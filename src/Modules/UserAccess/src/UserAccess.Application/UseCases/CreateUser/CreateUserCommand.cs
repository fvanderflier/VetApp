using BuildingBlocks.Application.Mediation;

namespace UserAccess.Application.UseCases.CreateUser;

public class CreateUserCommand : ICommand<CreateUserDto>
{
    public required string Email { get; set; }
    public required string UserName { get; set; }
    public required string Password { get; set; }
    public required string FirstName { get; set; }
    public required string LastName { get; set; }
    public bool IsAdmin { get; set; }
}