namespace Loans.Application.Commands.Loans.RejectLoan;

public record RejectLoanCommand(Guid LoanId, string Reason);

