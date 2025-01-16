using Microsoft.EntityFrameworkCore;

using UserAccess.Application.Contracts;
using UserAccess.Domain;
using UserAccess.Infrastructure.Data;

namespace UserAccess.Infrastructure.Domain.Users;
 
public class UserRepository(UserAccessDbContext userAccessDbContext) : IUserRepository
{
    public Task<User?> GetUserByEmail(string email)
    {
        return userAccessDbContext.Users.Where(u => u.Email == email).FirstOrDefaultAsync();
    }

    public Task<User?> AddUser(User user)
    {
        throw new NotImplementedException();
    }
}