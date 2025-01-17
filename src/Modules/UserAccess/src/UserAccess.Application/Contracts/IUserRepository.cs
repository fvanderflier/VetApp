using UserAccess.Domain;

namespace UserAccess.Application.Contracts;

public interface IUserRepository
{
    Task<User?> GetUserByEmail(string email, CancellationToken cancellationToken);
    
    Task<User?> AddUser(User user, CancellationToken cancellationToken);
}