namespace Loans.Application.Queries.Loans.GetMyLoans;

using global::Loans.Application.DTOs;
using global::Loans.Application.Interfaces.Caching;
using global::Loans.Application.Interfaces.Persistence;

public class GetMyLoansQueryHandler
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICacheService _cacheService;
    private const string CacheKeyPrefix = "loans:user:";

    public GetMyLoansQueryHandler(IUnitOfWork unitOfWork, ICacheService cacheService)
    {
        _unitOfWork = unitOfWork;
        _cacheService = cacheService;
    }

    public async Task<IReadOnlyList<LoanDto>> HandleAsync(GetMyLoansQuery query, CancellationToken cancellationToken = default)
    {
        var cacheKey = $"{CacheKeyPrefix}{query.UserId}";

        var cached = await _cacheService.GetAsync<List<LoanDto>>(cacheKey, cancellationToken);
        if (cached is not null)
        {
            return cached;
        }

        var user = await _unitOfWork.Users.GetByIdAsync(query.UserId, cancellationToken);
        var loans = await _unitOfWork.Loans.GetByUserIdAsync(query.UserId, cancellationToken);

        var result = loans.Select(loan => new LoanDto(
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
        )).ToList();

        await _cacheService.SetAsync(cacheKey, result, TimeSpan.FromMinutes(5), cancellationToken);

        return result;
    }
}
