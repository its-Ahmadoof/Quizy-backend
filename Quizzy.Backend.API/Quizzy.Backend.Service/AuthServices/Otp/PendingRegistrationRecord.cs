using System;
using Quizzy.Backend.Core.Enum;

namespace Quizzy.Backend.Service.AuthServices.Otp;

public class PendingRegistrationRecord
{
    public string PhoneNumber { get; set; } = null!;
    public string? Email { get; set; }
    public string PasswordHash { get; set; } = null!;
    public string FirstName { get; set; } = null!;
    public string LastName { get; set; } = null!;
    public string? CountryCallingCode { get; set; }
    public UserRole Role { get; set; }
    public string OtpHash { get; set; } = null!;
    public DateTime ExpiresAt { get; set; }
    public int AttemptCount { get; set; }
}
