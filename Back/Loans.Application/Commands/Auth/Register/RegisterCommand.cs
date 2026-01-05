namespace Loans.Application.Commands.Auth.Register;

public record RegisterCommand(string Email, string Password, string FullName);

