using System;

namespace Quizzy.Backend.Service.AuthServices.Otp;

public class PasswordResetRecord
{
    public Guid UserId { get; set; }
    public string PhoneNumber { get; set; } = null!;
    public string OtpHash { get; set; } = null!;
    public DateTime ExpiresAt { get; set; }
    public int AttemptCount { get; set; }
}
