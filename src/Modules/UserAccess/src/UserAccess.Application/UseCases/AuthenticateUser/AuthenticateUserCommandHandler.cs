using BuildingBlocks.Application.Mediation;

using UserAccess.Application.Contracts;
using UserAccess.Domain.Exceptions;

namespace UserAccess.Application.UseCases.AuthenticateUser;

public sealed class AuthenticateUserCommandHandler(
    IUserRepository users,
    IPasswordManager passwordManager,
    ITokenManager tokenManager) : ICommandHandler<AuthenticateUserCommand, AuthenticationResultDto>
{
    public async Task<AuthenticationResultDto> Handle(AuthenticateUserCommand request, CancellationToken cancellationToken)
    {
        var user = await users.GetUserByEmail(request.Email, cancellationToken);
        if (user is null)
        {
            throw new IncorrectUserCredentialsException();
        }

        if (!passwordManager.VerifyPassword(request.Password, user.Password))
        {
            throw new IncorrectUserCredentialsException();
        }

        var token = tokenManager.CreateTokenForUserAsync(user.Id.Value.ToString(), user.Email, user.Roles.First().Value); // just get first role for now

        return new AuthenticationResultDto
        {
            AccessToken = token,
        };
    }
}