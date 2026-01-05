namespace Loans.Application.DTOs;

using Loans.Domain.Enums;

public record LoanDto(
    Guid Id,
    Guid UserId,
    string UserName,
    decimal Amount,
    int TermInMonths,
    string Purpose,
    LoanStatus Status,
    DateTime CreatedAt,
    DateTime? ApprovedAt,
    DateTime? RejectedAt,
    string? RejectionReason
);
