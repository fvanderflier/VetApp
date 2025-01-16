using MediatR;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

using UserAccess.Application.UseCases.AuthenticateUser;

namespace UserAccess.Module.Endpoints;


[Route("user-access/[controller]")]
[ApiController]
public class AuthController(IMediator mediator) : ControllerBase
{
    [AllowAnonymous]
    [HttpPost("")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> Login(AuthenticateUserCommand request)
    {
        var command = new AuthenticateUserCommand { Email = request.Email, Password = request.Password };
        
        var result = await mediator.Send(command);

        return Ok(result);
    }
}