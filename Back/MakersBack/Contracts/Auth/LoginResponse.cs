namespace Loans.Api.Contracts.Auth;

public record LoginResponse(
    string Token,
    string Email,
    string FullName,
    string Role
);

