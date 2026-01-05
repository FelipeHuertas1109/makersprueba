namespace Loans.Application.Commands.Auth.Login;

using global::Loans.Application.Interfaces.Auth;
using global::Loans.Application.Interfaces.Persistence;
using global::Loans.Domain.Exceptions;

public class LoginCommandHandler
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IPasswordHasher _passwordHasher;
    private readonly ITokenService _tokenService;

    public LoginCommandHandler(
        IUnitOfWork unitOfWork,
        IPasswordHasher passwordHasher,
        ITokenService tokenService)
    {
        _unitOfWork = unitOfWork;
        _passwordHasher = passwordHasher;
        _tokenService = tokenService;
    }

    public async Task<LoginResult> HandleAsync(LoginCommand command, CancellationToken cancellationToken = default)
    {
        var user = await _unitOfWork.Users.GetByEmailAsync(command.Email.ToLowerInvariant(), cancellationToken);

        if (user is null || !_passwordHasher.Verify(command.Password, user.PasswordHash))
        {
            throw new DomainException("Credenciales inválidas.");
        }

        var token = _tokenService.GenerateToken(user);

        return new LoginResult(token, user.Email, user.FullName, user.Role.ToString());
    }
}

public record LoginResult(string Token, string Email, string FullName, string Role);
