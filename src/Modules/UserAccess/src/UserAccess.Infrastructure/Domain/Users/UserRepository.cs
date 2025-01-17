using Microsoft.EntityFrameworkCore;

using UserAccess.Application.Contracts;
using UserAccess.Domain;
using UserAccess.Infrastructure.Data;

namespace UserAccess.Infrastructure.Domain.Users;
 
public class UserRepository(UserAccessDbContext userAccessDbContext) : IUserRepository
{
    public Task<User?> GetUserByEmail(string email, CancellationToken cancellationToken)
    {
        return userAccessDbContext.Users.Where(u => u.Email == email).FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<User?> AddUser(User user, CancellationToken cancellationToken)
    {
        var userEntry = await userAccessDbContext.Users.AddAsync(user, cancellationToken);

        await userAccessDbContext.SaveChangesAsync(cancellationToken);

        return userEntry.Entity;
    }
}