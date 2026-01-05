namespace Loans.Application.Interfaces.Auth;

using Loans.Domain.Entities;

public interface ITokenService
{
    string GenerateToken(User user);
}

