using Quizzy.Backend.Core.Enum;

namespace Quizzy.Backend.Service.DTOs.Users.Requests;

public record CreateUserDto(
    string FirstName,
    string LastName,
    string Email,
    string Password,
    string CountryCallingCode,
    string PhoneNumber,
    UserRole Role,
    string? Description = null,
    string? Url = null);

public record UpdateUserDto(
    Guid Id,
    string FirstName,
    string LastName,
    string Email,
    string? PhoneNumber,
    string? CountryCallingCode,
    UserRole Role,
    string? Password = null,
    string? Description = null,
    string? Url = null);
