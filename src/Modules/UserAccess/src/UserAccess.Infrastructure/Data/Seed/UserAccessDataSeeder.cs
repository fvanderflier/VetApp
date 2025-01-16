using BuildingBlocks.Infrastructure.EFCore;

using Microsoft.EntityFrameworkCore;

using UserAccess.Application.Contracts;
using UserAccess.Domain;

namespace UserAccess.Infrastructure.Data.Seed;

public class UserAccessDataSeeder(
    UserAccessDbContext userAccessDbContext, 
    IPasswordManager passwordManager)
    : IDataSeeder
{
    public async Task SeedAllAsync()
    {
        if (await userAccessDbContext.Database.CanConnectAsync())
        { 
            await SeedUsers();
        }
    }
    private async Task SeedUsers()
    {
        if (!await userAccessDbContext.Users.AnyAsync())
        {
            var myPassword = passwordManager.HashPassword("fiki1993");
            await userAccessDbContext.Users.AddRangeAsync([
                User.CreateAdmin(
                    "fvanderflier", 
                    myPassword, 
                    "fvanderflier@test.com", 
                    "Filip", 
                    "van der Flier", 
                    "fikjo")
            
            ]);
            await userAccessDbContext.SaveChangesAsync();
        }
       
    }


}