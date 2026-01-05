namespace Loans.Infrastructure.Caching;

public static class CacheKeys
{
    public const string AllLoans = "loans:all";
    public const string UserLoansPrefix = "loans:user:";
    public const string LoanPrefix = "loans:";

    public static string UserLoans(Guid userId) => $"{UserLoansPrefix}{userId}";
    public static string Loan(Guid loanId) => $"{LoanPrefix}{loanId}";
}

