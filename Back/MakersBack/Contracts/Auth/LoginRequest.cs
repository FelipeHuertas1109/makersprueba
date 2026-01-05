namespace Loans.Api.Contracts.Auth;

using System.ComponentModel.DataAnnotations;

public record LoginRequest(
    [Required(ErrorMessage = "El email es requerido.")]
    [EmailAddress(ErrorMessage = "El email no es válido.")]
    string Email,

    [Required(ErrorMessage = "La contraseña es requerida.")]
    string Password
);

