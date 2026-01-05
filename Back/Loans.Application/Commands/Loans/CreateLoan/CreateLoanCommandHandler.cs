namespace Loans.Application.Commands.Loans.CreateLoan;

using global::Loans.Application.DTOs;
using global::Loans.Application.Interfaces.Caching;
using global::Loans.Application.Interfaces.Persistence;
using global::Loans.Domain.Entities;

public class CreateLoanCommandHandler
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICacheService _cacheService;

    public CreateLoanCommandHandler(IUnitOfWork unitOfWork, ICacheService cacheService)
    {
        _unitOfWork = unitOfWork;
        _cacheService = cacheService;
    }

    public async Task<LoanDto> HandleAsync(CreateLoanCommand command, CancellationToken cancellationToken = default)
    {
        var user = await _unitOfWork.Users.GetByIdAsync(command.UserId, cancellationToken)
            ?? throw new InvalidOperationException("Usuario no encontrado.");

        var loan = Loan.Create(command.UserId, command.Amount, command.TermInMonths, command.Purpose);

        await _unitOfWork.Loans.AddAsync(loan, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        await _cacheService.RemoveAsync($"loans:user:{command.UserId}", cancellationToken);
        await _cacheService.RemoveAsync("loans:all", cancellationToken);

        return new LoanDto(
            loan.Id,
            loan.UserId,
            user.FullName,
            loan.Amount,
            loan.TermInMonths,
            loan.Purpose,
            loan.Status,
            loan.CreatedAt,
            loan.ApprovedAt,
            loan.RejectedAt,
            loan.RejectionReason
        );
    }
}
