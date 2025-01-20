using Ambulance.Application.UseCases.Contracts;
using Ambulance.Domain.Staff;

using BuildingBlocks.Application.Mediation;

namespace Ambulance.Application.UseCases.CreateStaffMember;

public sealed class CreateStaffMemberCommandHandler(IAmbulanceDbContext dbContext) : ICommandHandler<CreateStaffMemberCommand, Guid>
{
    public async Task<Guid> Handle(CreateStaffMemberCommand request, CancellationToken cancellationToken = default)
    {
        var staffMember = new StaffMember(request.Id, request.Name, request.Email);
        
        await dbContext.StaffMembers.AddAsync(staffMember, cancellationToken);

        await dbContext.SaveChangesAsync(cancellationToken);
        
        return staffMember.Id.Value;
    }
}