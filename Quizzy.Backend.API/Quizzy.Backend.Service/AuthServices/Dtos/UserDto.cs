
using Quizzy.Backend.Core.Enum;

namespace Quizzy.Backend.Service.AuthServices.Dtos;

public class UserDto
{
    public required Guid Id { get; set; }
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public string? Email { get; set; }
    public string? PhoneNumber { get; set; }
    public string? CountryCallingCode { get; set; }
    public required UserRole Role { get; set; }
}
