using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

using UserAccess.Domain;
using UserAccess.Infrastructure.Domain.Users;

namespace UserAccess.Infrastructure.Data;

public class UserAccessDbContext(DbContextOptions options, ILoggerFactory loggerFactory) : DbContext(options)
{
    public DbSet<User> Users { get; set; } = default!;
    
    private readonly ILoggerFactory _loggerFactory = loggerFactory;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfiguration(new UserEntityTypeConfiguration());
    }
}