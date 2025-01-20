using Ambulance.Domain.Staff;

using Microsoft.EntityFrameworkCore;

namespace Ambulance.Application.UseCases.Contracts;

public interface IAmbulanceDbContext
{
    DbSet<StaffMember> StaffMembers { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken);
}