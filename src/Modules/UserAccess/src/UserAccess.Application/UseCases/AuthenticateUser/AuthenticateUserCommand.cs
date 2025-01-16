using BuildingBlocks.Application.Mediation;

namespace UserAccess.Application.UseCases.AuthenticateUser;

public sealed record AuthenticateUserCommand : ICommand<AuthenticationResultDto>
{
    public required string Email { get; set; }
    public required string Password { get; set; }
}