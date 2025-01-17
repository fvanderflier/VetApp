using MediatR;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

using UserAccess.Application.UseCases.AuthenticateUser;
using UserAccess.Application.UseCases.CreateUser;

namespace UserAccess.Module.Endpoints;


[Route("user-access/[controller]")]
[ApiController]
public class AuthController(IMediator mediator) : ControllerBase
{
    [AllowAnonymous]
    [HttpPost("login")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> Login(AuthenticateUserCommand request)
    {
        var command = new AuthenticateUserCommand { Email = request.Email, Password = request.Password };
        
        var result = await mediator.Send(command);

        return Ok(result);
    }
    
    [Authorize]
    [HttpPost("register")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> Register(CreateUserCommand request)
    {
        var result = await mediator.Send(request);

        return Ok(result);
    }
}


