using Ambulance.Domain.Staff;
using Ambulance.Infrastructure.Data.Constants;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Ambulance.Infrastructure.Domain;

internal sealed class StaffMemberEntityConfiguration : IEntityTypeConfiguration<StaffMember>
{
    public void Configure(EntityTypeBuilder<StaffMember> builder)
    {
        builder.ToTable("StaffMembers", DataConstants.AmbulanceSchemaName);

        builder.HasKey(entity => entity.Id);

        builder.HasIndex(entity => entity.Email)
            .IsUnique();
        
        builder.Property(entity => entity.Email)
            .HasColumnName("Email");
        builder.Property(entity => entity.Name)
            .HasColumnName("Name");
    }
}