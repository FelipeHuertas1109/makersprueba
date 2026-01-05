namespace Loans.Api.Contracts.Loans;

using System.ComponentModel.DataAnnotations;

public record CreateLoanRequest(
    [Required(ErrorMessage = "El monto es requerido.")]
    [Range(0.01, double.MaxValue, ErrorMessage = "El monto debe ser mayor a cero.")]
    decimal Amount,

    [Required(ErrorMessage = "El plazo es requerido.")]
    [Range(1, 120, ErrorMessage = "El plazo debe estar entre 1 y 120 meses.")]
    int TermInMonths,

    [Required(ErrorMessage = "El propósito es requerido.")]
    [StringLength(500, ErrorMessage = "El propósito no puede exceder 500 caracteres.")]
    string Purpose
);
