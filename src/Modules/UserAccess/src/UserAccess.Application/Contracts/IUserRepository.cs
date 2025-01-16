using UserAccess.Domain;

namespace UserAccess.Application.Contracts;

public interface IUserRepository
{
    Task<User?> GetUserByEmail(string email);
    
    Task<User?> AddUser(User user);
}