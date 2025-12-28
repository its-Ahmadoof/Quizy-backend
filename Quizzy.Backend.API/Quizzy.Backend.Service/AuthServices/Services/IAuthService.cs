using Quizzy.Backend.Core.Common;
using Quizzy.Backend.Service.AuthServices.Dtos;

namespace Quizzy.Backend.Service.AuthServices.Services;

public interface IAuthService
{
    Task<AuthDto> RegisterAsync(RegisterDto model, CancellationToken ct = default);
    Task<AuthDto> VerifyOtpAsync(VerifyOtpDto model, CancellationToken ct = default);
    Task<AuthDto> LogInAsync(LogInDto model, CancellationToken ct = default);
    Task<Result<UserDto>> UpdateProfileAsync(Guid userId, UpdateProfileDto model, CancellationToken ct = default);
    Task<Result<string>> RequestPasswordResetAsync(ForgotPasswordRequestDto model, CancellationToken ct = default);
    Task<Result<string>> ResetPasswordAsync(ResetPasswordDto model, CancellationToken ct = default);
    Task<Result<string>> ChangePasswordAsync(Guid userId, ChangePasswordDto model, CancellationToken ct = default);
    Task<Result<UserDto>> GetCurrentUserAsync(Guid userId, CancellationToken ct = default);
}
