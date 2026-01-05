namespace Loans.Application.Queries.Loans.GetAdminLoans;

using global::Loans.Application.DTOs;
using global::Loans.Application.Interfaces.Caching;
using global::Loans.Application.Interfaces.Persistence;

public class GetAdminLoansQueryHandler
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICacheService _cacheService;
    private const string CacheKey = "loans:all";

    public GetAdminLoansQueryHandler(IUnitOfWork unitOfWork, ICacheService cacheService)
    {
        _unitOfWork = unitOfWork;
        _cacheService = cacheService;
    }

    public async Task<IReadOnlyList<LoanDto>> HandleAsync(GetAdminLoansQuery query, CancellationToken cancellationToken = default)
    {
        var cached = await _cacheService.GetAsync<List<LoanDto>>(CacheKey, cancellationToken);
        if (cached is not null)
        {
            return cached;
        }

        var loans = await _unitOfWork.Loans.GetAllAsync(cancellationToken);

        var result = new List<LoanDto>();

        foreach (var loan in loans)
        {
            var user = await _unitOfWork.Users.GetByIdAsync(loan.UserId, cancellationToken);
            result.Add(new LoanDto(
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
            ));
        }

        await _cacheService.SetAsync(CacheKey, result, TimeSpan.FromMinutes(5), cancellationToken);

        return result;
    }
}
