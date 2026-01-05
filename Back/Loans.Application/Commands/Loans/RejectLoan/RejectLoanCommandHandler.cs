namespace Loans.Application.Commands.Loans.RejectLoan;

using global::Loans.Application.DTOs;
using global::Loans.Application.Interfaces.Caching;
using global::Loans.Application.Interfaces.Persistence;

public class RejectLoanCommandHandler
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICacheService _cacheService;

    public RejectLoanCommandHandler(IUnitOfWork unitOfWork, ICacheService cacheService)
    {
        _unitOfWork = unitOfWork;
        _cacheService = cacheService;
    }

    public async Task<LoanDto> HandleAsync(RejectLoanCommand command, CancellationToken cancellationToken = default)
    {
        var loan = await _unitOfWork.Loans.GetByIdAsync(command.LoanId, cancellationToken)
            ?? throw new InvalidOperationException("Préstamo no encontrado.");

        var user = await _unitOfWork.Users.GetByIdAsync(loan.UserId, cancellationToken);

        await _unitOfWork.BeginTransactionAsync(cancellationToken);

        try
        {
            loan.Reject(command.Reason);

            _unitOfWork.Loans.Update(loan);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            await _unitOfWork.CommitTransactionAsync(cancellationToken);

            await _cacheService.RemoveAsync($"loans:user:{loan.UserId}", cancellationToken);
            await _cacheService.RemoveAsync("loans:all", cancellationToken);

            return new LoanDto(
                loan.Id,
                loan.UserId,
                user?.FullName ?? "Desconocido",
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
        catch
        {
            await _unitOfWork.RollbackTransactionAsync(cancellationToken);
            throw;
        }
    }
}
