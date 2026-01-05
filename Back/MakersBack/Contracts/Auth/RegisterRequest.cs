namespace Loans.Api.Contracts.Auth;

using System.ComponentModel.DataAnnotations;

public record RegisterRequest(
    [Required(ErrorMessage = "El email es requerido.")]
    [EmailAddress(ErrorMessage = "El email no es válido.")]
    string Email,

    [Required(ErrorMessage = "La contraseña es requerida.")]
    [MinLength(6, ErrorMessage = "La contraseña debe tener al menos 6 caracteres.")]
    string Password,

    [Required(ErrorMessage = "El nombre completo es requerido.")]
    [MinLength(2, ErrorMessage = "El nombre completo debe tener al menos 2 caracteres.")]
    string FullName
);

