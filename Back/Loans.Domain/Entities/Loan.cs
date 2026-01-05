namespace Loans.Domain.Entities;

using Loans.Domain.Enums;
using Loans.Domain.Exceptions;

public class Loan
{
    public Guid Id { get; private set; }
    public Guid UserId { get; private set; }
    public decimal Amount { get; private set; }
    public int TermInMonths { get; private set; }
    public string Purpose { get; private set; } = string.Empty;
    public LoanStatus Status { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? ApprovedAt { get; private set; }
    public DateTime? RejectedAt { get; private set; }
    public string? RejectionReason { get; private set; }

    public User? User { get; private set; }

    private Loan() { }

    public static Loan Create(Guid userId, decimal amount, int termInMonths, string purpose)
    {
        if (amount <= 0)
            throw new DomainException("El monto del préstamo debe ser mayor a cero.");

        if (termInMonths <= 0)
            throw new DomainException("El plazo debe ser mayor a cero.");

        if (termInMonths > 120)
            throw new DomainException("El plazo no puede exceder 120 meses.");

        if (string.IsNullOrWhiteSpace(purpose))
            throw new DomainException("El propósito del préstamo es requerido.");

        return new Loan
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            Amount = amount,
            TermInMonths = termInMonths,
            Purpose = purpose.Trim(),
            Status = LoanStatus.Pending,
            CreatedAt = DateTime.UtcNow
        };
    }

    public void Approve()
    {
        if (Status != LoanStatus.Pending)
            throw new InvalidLoanStateException(Status, LoanStatus.Approved);

        Status = LoanStatus.Approved;
        ApprovedAt = DateTime.UtcNow;
    }

    public void Reject(string reason)
    {
        if (Status != LoanStatus.Pending)
            throw new InvalidLoanStateException(Status, LoanStatus.Rejected);

        if (string.IsNullOrWhiteSpace(reason))
            throw new DomainException("Se requiere una razón para rechazar el préstamo.");

        Status = LoanStatus.Rejected;
        RejectedAt = DateTime.UtcNow;
        RejectionReason = reason.Trim();
    }
}
