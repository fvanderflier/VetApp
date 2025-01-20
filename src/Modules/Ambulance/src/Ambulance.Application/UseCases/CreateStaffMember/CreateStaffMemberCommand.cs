using BuildingBlocks.Application.Mediation;

namespace Ambulance.Application.UseCases.CreateStaffMember;

public class CreateStaffMemberCommand : ICommand<Guid>
{
    public Guid Id { get; set; }

    public required string Name { get; set; }
    
    public required string Email { get; set; }
}