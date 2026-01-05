namespace Loans.Api.Controllers;

using Loans.Api.Contracts.Auth;
using Loans.Application.Commands.Auth.Login;
using Loans.Application.Commands.Auth.Register;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly LoginCommandHandler _loginHandler;
    private readonly RegisterCommandHandler _registerHandler;

    public AuthController(
        LoginCommandHandler loginHandler,
        RegisterCommandHandler registerHandler)
    {
        _loginHandler = loginHandler;
        _registerHandler = registerHandler;
    }

    [HttpPost("login")]
    [ProducesResponseType(typeof(LoginResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<LoginResponse>> Login([FromBody] LoginRequest request, CancellationToken cancellationToken)
    {
        var command = new LoginCommand(request.Email, request.Password);
        var result = await _loginHandler.HandleAsync(command, cancellationToken);

        return Ok(new LoginResponse(result.Token, result.Email, result.FullName, result.Role));
    }

    [HttpPost("register")]
    [ProducesResponseType(typeof(LoginResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<LoginResponse>> Register([FromBody] RegisterRequest request, CancellationToken cancellationToken)
    {
        var command = new RegisterCommand(request.Email, request.Password, request.FullName);
        var result = await _registerHandler.HandleAsync(command, cancellationToken);

        return Ok(new LoginResponse(result.Token, result.Email, result.FullName, result.Role));
    }
}

