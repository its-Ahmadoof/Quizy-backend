namespace Quizzy.Backend.Service.AuthServices.Otp;

public interface IPasswordResetOtpStore
{
    Task StoreAsync(PasswordResetRecord record, CancellationToken ct = default);
    Task<PasswordResetRecord?> GetAsync(string phoneNumber, CancellationToken ct = default);
    Task<PasswordResetRecord?> GetByOtpCodeAsync(string otpCode, CancellationToken ct = default);
    Task UpdateAsync(PasswordResetRecord record, CancellationToken ct = default);
    Task RemoveAsync(string phoneNumber, CancellationToken ct = default);
}
