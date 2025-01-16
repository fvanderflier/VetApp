using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

using UserAccess.Domain;

namespace UserAccess.Infrastructure.Domain.Users;

internal class UserEntityTypeConfiguration : IEntityTypeConfiguration<User>
{
    private const string SchemaName = "users";
    
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.ToTable("Users", SchemaName);

        builder.HasKey(x => x.Id);

        builder.Property<string>(x => x.Login).HasColumnName("Login");
        builder.Property<string>(x => x.Email).HasColumnName("Email");
        builder.Property<string>(x => x.Password).HasColumnName("Password");
        builder.Property<bool>(x => x.IsActive).HasColumnName("IsActive");
        builder.Property<string>(x => x.FirstName).HasColumnName("FirstName");
        builder.Property<string>(x => x.LastName).HasColumnName("LastName");
        builder.Property<string>(x => x.Name).HasColumnName("Name");

        builder.OwnsMany<UserRole>(x => x.Roles, b =>
        {
            b.WithOwner().HasForeignKey("UserId");
            b.ToTable("UserRoles", SchemaName);
            b.Property<UserId>("UserId");
            b.Property<string>("Value").HasColumnName("RoleCode");
            b.HasKey("UserId", "Value");
        });
    }
}