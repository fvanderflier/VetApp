using BuildingBlocks.Application.Mediation;

using UserAccess.Application.Contracts;
using UserAccess.Domain;
using UserAccess.Domain.Exceptions;

namespace UserAccess.Application.UseCases.CreateUser;

public class CreateUserCommandHandler(IUserRepository repository, IPasswordManager passwordManager) 
    : ICommandHandler<CreateUserCommand, CreateUserDto>
{
    public async Task<CreateUserDto> Handle(CreateUserCommand request, CancellationToken cancellationToken)
    {
        var hashedUserPassword = passwordManager.HashPassword(request.Password);
        var user = 
            request.IsAdmin 
                ? User.CreateAdmin(request.UserName,
                    hashedUserPassword,
                    request.Email,
                    request.FirstName,
                    request.LastName,
                    $"{request.FirstName} {request.LastName}") 
                : User.CreateUser(Guid.NewGuid(),
                    request.UserName,
                    hashedUserPassword,
                    request.Email,
                    request.FirstName,
                    request.LastName);
        
        var createdUser = await repository.AddUser(user, cancellationToken);
        if (createdUser is null)
        {
            throw new UserCreationFailedException();
        }

        return new CreateUserDto() { Id = createdUser.Id.Value, Email = createdUser.Email };
    }
}