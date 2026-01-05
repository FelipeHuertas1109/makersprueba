namespace Loans.Application.DTOs;

using Loans.Domain.Enums;

public record UserDto(
    Guid Id,
    string Email,
    string FullName,
    UserRole Role,
    DateTime CreatedAt
);

