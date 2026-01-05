namespace Loans.Application.Commands.Loans.CreateLoan;

public record CreateLoanCommand(Guid UserId, decimal Amount, int TermInMonths, string Purpose);
