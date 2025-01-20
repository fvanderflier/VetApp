using Ambulance.Application.UseCases.CreateStaffMember;

using MassTransit;

using MediatR;

using UserAccess.Contracts;

namespace Ambulance.Module.Consumers;

public class UserCreatedConsumer(IMediator mediator) : IConsumer<UserCreated>
{
    public async Task Consume(ConsumeContext<UserCreated> context)
    {
        var command = new CreateStaffMemberCommand()
        {
            Email = context.Message.Email,
            Name = $"{context.Message.FirstName} {context.Message.LastName}",
            Id = context.Message.UserId
        };
        
        await mediator.Send(command) ;
    }
}