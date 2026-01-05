namespace Loans.Application.Commands.Auth.Register;

using global::Loans.Application.Interfaces.Auth;
using global::Loans.Application.Interfaces.Persistence;
using global::Loans.Domain.Entities;
using global::Loans.Domain.Enums;
using global::Loans.Domain.Exceptions;

public class RegisterCommandHandler
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IPasswordHasher _passwordHasher;
    private readonly ITokenService _tokenService;

    public RegisterCommandHandler(
        IUnitOfWork unitOfWork,
        IPasswordHasher passwordHasher,
        ITokenService tokenService)
    {
        _unitOfWork = unitOfWork;
        _passwordHasher = passwordHasher;
        _tokenService = tokenService;
    }

    public async Task<RegisterResult> HandleAsync(RegisterCommand command, CancellationToken cancellationToken = default)
    {
        var email = command.Email.ToLowerInvariant().Trim();

        var userExists = await _unitOfWork.Users.ExistsAsync(email, cancellationToken);
        if (userExists)
        {
            throw new DomainException("El email ya está registrado.");
        }

        if (string.IsNullOrWhiteSpace(command.Password) || command.Password.Length < 6)
        {
            throw new DomainException("La contraseña debe tener al menos 6 caracteres.");
        }

        if (string.IsNullOrWhiteSpace(command.FullName))
        {
            throw new DomainException("El nombre completo es requerido.");
        }

        var passwordHash = _passwordHasher.Hash(command.Password);

        var user = User.Create(email, passwordHash, command.FullName.Trim(), UserRole.User);

        await _unitOfWork.Users.AddAsync(user, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var token = _tokenService.GenerateToken(user);

        return new RegisterResult(token, user.Email, user.FullName, user.Role.ToString());
    }
}

public record RegisterResult(string Token, string Email, string FullName, string Role);

