namespace Loans.Api.Contracts.Loans;

using System.ComponentModel.DataAnnotations;

public record RejectLoanRequest(
    [Required(ErrorMessage = "La razón del rechazo es requerida.")]
    [StringLength(500, ErrorMessage = "La razón no puede exceder 500 caracteres.")]
    string Reason
);

