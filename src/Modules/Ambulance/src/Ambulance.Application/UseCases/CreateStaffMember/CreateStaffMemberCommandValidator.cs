using FluentValidation;

namespace Ambulance.Application.UseCases.CreateStaffMember;

public class CreateStaffMemberCommandValidator 
    : AbstractValidator<CreateStaffMemberCommand>
{
    public CreateStaffMemberCommandValidator()
    {
        RuleFor(command => command.Email)
            .NotEmpty()
            .EmailAddress();

        RuleFor(command => command.Name)
            .NotEmpty();
    }
}