namespace Loans.Api.Controllers;

using System.Security.Claims;
using Loans.Api.Contracts.Loans;
using Loans.Application.Commands.Loans.ApproveLoan;
using Loans.Application.Commands.Loans.CreateLoan;
using Loans.Application.Commands.Loans.RejectLoan;
using Loans.Application.DTOs;
using Loans.Application.Queries.Loans.GetAdminLoans;
using Loans.Application.Queries.Loans.GetMyLoans;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class LoansController : ControllerBase
{
    private readonly CreateLoanCommandHandler _createHandler;
    private readonly ApproveLoanCommandHandler _approveHandler;
    private readonly RejectLoanCommandHandler _rejectHandler;
    private readonly GetMyLoansQueryHandler _getMyLoansHandler;
    private readonly GetAdminLoansQueryHandler _getAdminLoansHandler;

    public LoansController(
        CreateLoanCommandHandler createHandler,
        ApproveLoanCommandHandler approveHandler,
        RejectLoanCommandHandler rejectHandler,
        GetMyLoansQueryHandler getMyLoansHandler,
        GetAdminLoansQueryHandler getAdminLoansHandler)
    {
        _createHandler = createHandler;
        _approveHandler = approveHandler;
        _rejectHandler = rejectHandler;
        _getMyLoansHandler = getMyLoansHandler;
        _getAdminLoansHandler = getAdminLoansHandler;
    }

    private Guid GetCurrentUserId()
    {
        var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? throw new UnauthorizedAccessException("Usuario no autenticado.");
        return Guid.Parse(userIdClaim);
    }

    [HttpPost]
    [ProducesResponseType(typeof(LoanResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<LoanResponse>> CreateLoan([FromBody] CreateLoanRequest request, CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId();
        var command = new CreateLoanCommand(userId, request.Amount, request.TermInMonths, request.Purpose);
        var result = await _createHandler.HandleAsync(command, cancellationToken);

        return CreatedAtAction(nameof(GetMyLoans), ToResponse(result));
    }

    [HttpGet("my")]
    [ProducesResponseType(typeof(IEnumerable<LoanResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<LoanResponse>>> GetMyLoans(CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId();
        var query = new GetMyLoansQuery(userId);
        var result = await _getMyLoansHandler.HandleAsync(query, cancellationToken);

        return Ok(result.Select(ToResponse));
    }

    [HttpGet("admin")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(typeof(IEnumerable<LoanResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<IEnumerable<LoanResponse>>> GetAllLoans(CancellationToken cancellationToken)
    {
        var query = new GetAdminLoansQuery();
        var result = await _getAdminLoansHandler.HandleAsync(query, cancellationToken);

        return Ok(result.Select(ToResponse));
    }

    [HttpPost("{id:guid}/approve")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(typeof(LoanResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<LoanResponse>> ApproveLoan(Guid id, CancellationToken cancellationToken)
    {
        var command = new ApproveLoanCommand(id);
        var result = await _approveHandler.HandleAsync(command, cancellationToken);

        return Ok(ToResponse(result));
    }

    [HttpPost("{id:guid}/reject")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(typeof(LoanResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<LoanResponse>> RejectLoan(Guid id, [FromBody] RejectLoanRequest request, CancellationToken cancellationToken)
    {
        var command = new RejectLoanCommand(id, request.Reason);
        var result = await _rejectHandler.HandleAsync(command, cancellationToken);

        return Ok(ToResponse(result));
    }

    private static LoanResponse ToResponse(LoanDto dto) => new(
        dto.Id,
        dto.UserId,
        dto.UserName,
        dto.Amount,
        dto.TermInMonths,
        dto.Purpose,
        dto.Status.ToString(),
        dto.CreatedAt,
        dto.ApprovedAt,
        dto.RejectedAt,
        dto.RejectionReason
    );
}
