namespace Quizzy.Backend.Service.AuthServices.Otp;

public interface IRegistrationOtpStore
{
    Task StoreAsync(PendingRegistrationRecord record, CancellationToken ct = default);
    Task<PendingRegistrationRecord?> GetAsync(string phoneNumber, CancellationToken ct = default);
    Task UpdateAsync(PendingRegistrationRecord record, CancellationToken ct = default);
    Task RemoveAsync(string phoneNumber, CancellationToken ct = default);
}
