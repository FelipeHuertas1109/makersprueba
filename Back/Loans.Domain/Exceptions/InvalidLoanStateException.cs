namespace Loans.Domain.Exceptions;

using Loans.Domain.Enums;

public class InvalidLoanStateException : DomainException
{
    public LoanStatus CurrentStatus { get; }
    public LoanStatus AttemptedStatus { get; }

    public InvalidLoanStateException(LoanStatus currentStatus, LoanStatus attemptedStatus)
        : base($"No se puede cambiar el estado del préstamo de '{currentStatus}' a '{attemptedStatus}'.")
    {
        CurrentStatus = currentStatus;
        AttemptedStatus = attemptedStatus;
    }
}

