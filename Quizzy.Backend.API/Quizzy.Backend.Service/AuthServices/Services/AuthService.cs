
using System;
using System.Linq;
using System.Security.Cryptography;
using Microsoft.Extensions.Logging;
using Quizzy.Backend.Core.Common;
using Quizzy.Backend.Core.Entities;
using Quizzy.Backend.Core.Enum;
using Quizzy.Backend.Core.Interfaces;
using Quizzy.Backend.Service.Auth_Service.Hasher;
using Quizzy.Backend.Service.Auth_Service.TokenGenerator;
using Quizzy.Backend.Service.AuthServices.Dtos;
using Quizzy.Backend.Service.AuthServices.GreenApi;
using Quizzy.Backend.Service.AuthServices.Otp;

namespace Quizzy.Backend.Service.AuthServices.Services;

public class AuthService : IAuthService
{
    private const int MaxOtpAttempts = 5;

    private readonly IPasswordHasher _passwordHasher;
    private readonly IUnitOfWork _uow;
    private readonly IJwtTokenGenerator _jwtTokenGenerator;
    private readonly IGreenApiWhatsAppClient _whatsAppClient;
    private readonly IRegistrationOtpStore _otpStore;
    private readonly IPasswordResetOtpStore _passwordResetOtpStore;
    private readonly ILogger<AuthService> _logger;

    public AuthService(
        IUnitOfWork uow,
        IPasswordHasher passwordHasher,
        IJwtTokenGenerator jwtTokenGenerator,
        IGreenApiWhatsAppClient whatsAppClient,
        IRegistrationOtpStore otpStore,
        IPasswordResetOtpStore passwordResetOtpStore,
        ILogger<AuthService> logger)
    {
        _uow = uow;
        _passwordHasher = passwordHasher;
        _jwtTokenGenerator = jwtTokenGenerator;
        _whatsAppClient = whatsAppClient;
        _otpStore = otpStore;
        _passwordResetOtpStore = passwordResetOtpStore;
        _logger = logger;
    }

    public async Task<AuthDto> RegisterAsync(RegisterDto model, CancellationToken ct = default)
    {
        var normalizedCountryCode = NormalizeCountryCallingCode(model.CountryCallingCode);
        if (string.IsNullOrWhiteSpace(normalizedCountryCode))
        {
            return BuildError("Country calling code is required.");
        }

        var normalizedPhone = NormalizePhoneNumber(model.PhoneNumber, normalizedCountryCode);
        var fallbackPhone = NormalizePhoneNumber(model.PhoneNumber);

        if (string.IsNullOrWhiteSpace(normalizedPhone))
        {
            return BuildError("Phone number is required.");
        }

        var existingByPhone = await _uow.UserRepository.GetByItemAsync(u => u.PhoneNumber == normalizedPhone);
        if (existingByPhone is not null)
        {
            return BuildError("Phone number is already registered.");
        }

        if (!string.IsNullOrWhiteSpace(fallbackPhone) && fallbackPhone != normalizedPhone)
        {
            var existingLegacyPhone = await _uow.UserRepository.GetByItemAsync(u => u.PhoneNumber == fallbackPhone);
            if (existingLegacyPhone is not null)
            {
                return BuildError("Phone number is already registered.");
            }
        }

        if (!string.IsNullOrWhiteSpace(model.Email))
        {
            var normalizedEmail = model.Email.Trim();
            var existingByEmail = await _uow.UserRepository.GetByItemAsync(
                u => u.Email != null && u.Email == normalizedEmail);

            if (existingByEmail is not null)
            {
                return BuildError("Email is already registered.");
            }

            model.Email = normalizedEmail;
        }

        var otp = GenerateNumericOtp();

        var pending = new PendingRegistrationRecord
        {
            PhoneNumber = normalizedPhone,
            Email = model.Email,
            PasswordHash = _passwordHasher.HashPassword(model.Password),
            FirstName = model.FirstName,
            LastName = model.LastName,
            CountryCallingCode = normalizedCountryCode,
            Role = model.Role,
            OtpHash = RegistrationOtpStore.HashOtp(otp)
        };

        await _otpStore.StoreAsync(pending, ct);

        try
        {
            //await _whatsAppClient.SendOtpAsync(normalizedPhone, otp, normalizedCountryCode, ct);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to send OTP via Green API for phone {Phone}.", normalizedPhone);
            await _otpStore.RemoveAsync(normalizedPhone, ct);
            return BuildError("Unable to send verification code. Please try again later.");
        }

        return new AuthDto
        {
            Message = "Verification code sent via WhatsApp.",
            IsAuthenticated = false,
            RequiresVerification = true,
            PhoneNumber = normalizedPhone,
            CountryCallingCode = normalizedCountryCode,
            FirstName = model.FirstName,
            LastName = model.LastName,
            Email = model.Email,
            Role = model.Role.ToString()
        };
    }

    public async Task<AuthDto> VerifyOtpAsync(VerifyOtpDto model, CancellationToken ct = default)
    {
        var normalizedCountryCode = NormalizeCountryCallingCode(model.CountryCallingCode);
        var normalizedPhone = NormalizePhoneNumber(model.PhoneNumber, normalizedCountryCode);
        var fallbackPhone = NormalizePhoneNumber(model.PhoneNumber);

        if (string.IsNullOrWhiteSpace(normalizedPhone) && !string.IsNullOrWhiteSpace(fallbackPhone))
        {
            normalizedPhone = fallbackPhone;
        }

        if (string.IsNullOrWhiteSpace(normalizedPhone))
        {
            return BuildVerificationError("Verification code has expired or is invalid.");
        }

        var pending = await _otpStore.GetAsync(normalizedPhone, ct);
        if (pending is null && !string.IsNullOrWhiteSpace(fallbackPhone) && fallbackPhone != normalizedPhone)
        {
            pending = await _otpStore.GetAsync(fallbackPhone, ct);
        }

        // Test backdoor for QA: OTP "0000" passes without validation, but pending data must exist
        var isBypassOtp = model.OtpCode == "0000";

        if (pending is null)
        {
            return BuildVerificationError("Verification code has expired or is invalid.");
        }

        var pendingPhone = pending.PhoneNumber;

        if (!isBypassOtp && DateTime.UtcNow > pending.ExpiresAt)
        {
            await _otpStore.RemoveAsync(pendingPhone, ct);
            return BuildVerificationError("Verification code has expired. Please restart registration.");
        }

        if (!isBypassOtp && !IsOtpMatch(pending.OtpHash, model.OtpCode))
        {
            pending.AttemptCount += 1;

            if (pending.AttemptCount >= MaxOtpAttempts)
            {
                await _otpStore.RemoveAsync(pendingPhone, ct);
                return BuildError("Verification failed too many times. Please restart registration.");
            }

            await _otpStore.UpdateAsync(pending, ct);
            return BuildVerificationError("Invalid verification code.");
        }

        var user = CreateUserFromPending(pending, pendingPhone);

        await PersistUserAsync(user, ct);
        await _uow.CompleteAsync(ct);
        await _otpStore.RemoveAsync(pendingPhone, ct);

        var resolvedUser = await ResolvePersistedUserAsync(user, pendingPhone, ct) ?? user;

        var token = _jwtTokenGenerator.GenerateAccessToken(
            resolvedUser.Id,
            resolvedUser.PhoneNumber ?? string.Empty,
            resolvedUser.Role.ToString(),
            resolvedUser.Email);

        return new AuthDto
        {
            IsAuthenticated = true,
            RequiresVerification = false,
            Message = "Registration completed successfully.",
            Token = token,
            PhoneNumber = resolvedUser.PhoneNumber,
            CountryCallingCode = resolvedUser.CountryCallingCode ?? normalizedCountryCode,
            Email = resolvedUser.Email,
            FirstName = resolvedUser.FirstName,
            LastName = resolvedUser.LastName,
            Role = resolvedUser.Role.ToString(),
            UserId = resolvedUser.Id
        };
    }

    public async Task<AuthDto> LogInAsync(LogInDto model, CancellationToken ct = default)
    {
        var normalizedCountryCode = NormalizeCountryCallingCode(model.CountryCallingCode);
        var normalizedPhone = NormalizePhoneNumber(model.PhoneNumber, normalizedCountryCode);
        var fallbackPhone = NormalizePhoneNumber(model.PhoneNumber);
        var authModel = new AuthDto();

        User? user = null;

        if (!string.IsNullOrWhiteSpace(normalizedPhone))
        {
            user = await _uow.UserRepository.GetByItemAsync(u => u.PhoneNumber == normalizedPhone);
        }

        if (user is null && !string.IsNullOrWhiteSpace(fallbackPhone) && fallbackPhone != normalizedPhone)
        {
            user = await _uow.UserRepository.GetByItemAsync(u => u.PhoneNumber == fallbackPhone);
        }

        if (user == null || string.IsNullOrEmpty(user.Password))
        {
            return BuildError("Phone number or password is incorrect.");
        }

        var isValidPassword = _passwordHasher.VerifyHashedPassword(user.Password, model.Password);
        if (!isValidPassword)
        {
            return BuildError("Phone number or password is incorrect.");
        }

        var token = _jwtTokenGenerator.GenerateAccessToken(
            user.Id,
            user.PhoneNumber ?? string.Empty,
            user.Role.ToString(),
            user.Email);

        authModel.IsAuthenticated = true;
        authModel.RequiresVerification = false;
        authModel.Email = user.Email;
        authModel.PhoneNumber = user.PhoneNumber;
        authModel.CountryCallingCode = user.CountryCallingCode ?? normalizedCountryCode;
        authModel.FirstName = user.FirstName;
        authModel.LastName = user.LastName;
        authModel.Role = user.Role.ToString();
        authModel.Token = token;
        authModel.Message = "Login successful.";
        authModel.UserId = user.Id;

        return authModel;
    }

    public async Task<Result<UserDto>> UpdateProfileAsync(Guid userId, UpdateProfileDto model, CancellationToken ct = default)
    {
        var user = await _uow.UserRepository.GetByIdAsync(userId);
        if (user is null)
        {
            return Result<UserDto>.Failure("User not found.");
        }

        var firstName = NormalizeOptional(model.FirstName);
        if (firstName is not null)
        {
            user.FirstName = firstName;
        }

        var lastName = NormalizeOptional(model.LastName);
        if (lastName is not null)
        {
            user.LastName = lastName;
        }

        if (model.Email is not null)
        {
            var email = NormalizeOptional(model.Email);
            if (email is not null)
            {
                var existing = await _uow.UserRepository.GetByItemAsync(
                    u => u.Email != null && u.Email == email && u.Id != userId);
                if (existing is not null)
                {
                    return Result<UserDto>.Failure("Email is already in use.");
                }
            }

            user.Email = email;
        }

        user.UpdatedAt = DateTime.UtcNow;

        await _uow.UserRepository.UpdateAsync(user);
        await _uow.CompleteAsync(ct);

        return Result<UserDto>.Success(BuildUserDto(user));
    }

    public async Task<Result<string>> RequestPasswordResetAsync(ForgotPasswordRequestDto model, CancellationToken ct = default)
    {
        var normalizedCountryCode = NormalizeCountryCallingCode(model.CountryCallingCode);
        var normalizedPhone = NormalizePhoneNumber(model.PhoneNumber, normalizedCountryCode);
        var fallbackPhone = NormalizePhoneNumber(model.PhoneNumber);

        if (string.IsNullOrWhiteSpace(normalizedPhone) && !string.IsNullOrWhiteSpace(fallbackPhone))
        {
            normalizedPhone = fallbackPhone;
        }

        if (string.IsNullOrWhiteSpace(normalizedPhone))
        {
            return Result<string>.Failure("Phone number is required.");
        }

        User? user = null;

        if (!string.IsNullOrWhiteSpace(normalizedPhone))
        {
            user = await _uow.UserRepository.GetByItemAsync(u => u.PhoneNumber == normalizedPhone);
        }

        if (user is null && !string.IsNullOrWhiteSpace(fallbackPhone) && fallbackPhone != normalizedPhone)
        {
            user = await _uow.UserRepository.GetByItemAsync(u => u.PhoneNumber == fallbackPhone);
        }

        if (user is null)
        {
            return Result<string>.Failure("Account not found.");
        }

        var phoneForOtp = NormalizePhoneNumber(user.PhoneNumber ?? model.PhoneNumber, normalizedCountryCode);
        if (string.IsNullOrWhiteSpace(phoneForOtp))
        {
            phoneForOtp = normalizedPhone;
        }

        var otp = GenerateNumericOtp();
        var record = new PasswordResetRecord
        {
            PhoneNumber = phoneForOtp,
            UserId = user.Id,
            OtpHash = RegistrationOtpStore.HashOtp(otp)
        };

        await _passwordResetOtpStore.StoreAsync(record, ct);

        try
        {
            await _whatsAppClient.SendOtpAsync(phoneForOtp, otp, normalizedCountryCode, ct);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to send password reset OTP via Green API for phone {Phone}.", phoneForOtp);
            await _passwordResetOtpStore.RemoveAsync(phoneForOtp, ct);
            return Result<string>.Failure("Unable to send reset code. Please try again later.");
        }

        return Result<string>.Success("Reset code sent via WhatsApp.");
    }

    public async Task<Result<string>> ResetPasswordAsync(ResetPasswordDto model, CancellationToken ct = default)
    {
        // Test backdoor for QA: OTP "0000" passes without validation, but record must exist
        var isBypassOtp = model.OtpCode == "0000";

        var record = await _passwordResetOtpStore.GetByOtpCodeAsync(model.OtpCode, ct);

        if (record is null)
        {
            return Result<string>.Failure("Reset code has expired or is invalid.");
        }

        if (!isBypassOtp && DateTime.UtcNow > record.ExpiresAt)
        {
            await _passwordResetOtpStore.RemoveAsync(record.PhoneNumber, ct);
            return Result<string>.Failure("Reset code has expired. Please request a new one.");
        }

        var user = await _uow.UserRepository.GetByIdAsync(record.UserId);
        if (user is null)
        {
            await _passwordResetOtpStore.RemoveAsync(record.PhoneNumber, ct);
            return Result<string>.Failure("Account not found.");
        }

        user.Password = _passwordHasher.HashPassword(model.NewPassword);
        user.UpdatedAt = DateTime.UtcNow;

        await _uow.UserRepository.UpdateAsync(user);
        await _uow.CompleteAsync(ct);
        await _passwordResetOtpStore.RemoveAsync(record.PhoneNumber, ct);

        return Result<string>.Success("Password has been reset successfully.");
    }

    public async Task<Result<string>> ChangePasswordAsync(Guid userId, ChangePasswordDto model, CancellationToken ct = default)
    {
        if (model.NewPassword == model.OldPassword)
        {
            return Result<string>.Failure("New password must be different from the current password.");
        }

        var user = await _uow.UserRepository.GetByIdAsync(userId);
        if (user is null || string.IsNullOrEmpty(user.Password))
        {
            return Result<string>.Failure("User not found.");
        }

        var isOldPasswordValid = _passwordHasher.VerifyHashedPassword(user.Password, model.OldPassword);
        if (!isOldPasswordValid)
        {
            return Result<string>.Failure("Current password is incorrect.");
        }

        user.Password = _passwordHasher.HashPassword(model.NewPassword);
        user.UpdatedAt = DateTime.UtcNow;

        await _uow.UserRepository.UpdateAsync(user);
        await _uow.CompleteAsync(ct);

        return Result<string>.Success("Password changed successfully.");
    }

    public async Task<Result<UserDto>> GetCurrentUserAsync(Guid userId, CancellationToken ct = default)
    {
        var user = await _uow.UserRepository.GetByIdAsync(userId);
        if (user is null)
        {
            return Result<UserDto>.Failure("User not found.");
        }

        return Result<UserDto>.Success(BuildUserDto(user));
    }

    private static User CreateUserFromPending(PendingRegistrationRecord record, string normalizedPhone)
    {
        User user = record.Role switch
        {
            UserRole.Student => new Student(),
            UserRole.Teacher => new Teacher(),
            UserRole.SuperAdmin => new Admin(),
            _ => throw new InvalidOperationException($"Unsupported role '{record.Role}' for registration.")
        };

        user.Id = Guid.NewGuid();
        user.CreatedAt = DateTime.UtcNow;
        user.PhoneNumber = normalizedPhone;
        user.Email = record.Email;
        user.Password = record.PasswordHash;
        user.FirstName = record.FirstName;
        user.LastName = record.LastName;
        user.CountryCallingCode = record.CountryCallingCode;
        
        // Ensure Role matches the entity type for data integrity
        user.Role = record.Role;
        
        // Validate that role is consistent with type
        if (!user.IsRoleConsistent())
        {
            throw new InvalidOperationException($"Role '{record.Role}' does not match entity type '{user.GetType().Name}'");
        }

        return user;
    }

    private async Task PersistUserAsync(User user, CancellationToken ct)
    {
        // Validate role consistency before persisting
        if (!user.IsRoleConsistent())
        {
            throw new InvalidOperationException($"Cannot persist user: Role '{user.Role}' does not match entity type '{user.GetType().Name}'");
        }

        switch (user)
        {
            case Student student:
                await _uow.StudentRepository.AddAsync(student);
                break;
            case Teacher teacher:
                await _uow.TeacherRepository.AddAsync(teacher);
                break;
            case Admin admin:
                // If you have AdminRepository, use it; otherwise use UserRepository
                await _uow.UserRepository.AddAsync(admin);
                break;
            default:
                await _uow.UserRepository.AddAsync(user);
                break;
        }
    }

    private async Task<User?> ResolvePersistedUserAsync(User user, string normalizedPhone, CancellationToken ct)
    {
        return user switch
        {
            Student => await _uow.StudentRepository.GetByItemAsync(s => s.PhoneNumber == normalizedPhone),
            Teacher => await _uow.TeacherRepository.GetByItemAsync(t => t.PhoneNumber == normalizedPhone),
            Admin => await _uow.UserRepository.GetByItemAsync(u => u.PhoneNumber == normalizedPhone && u.Role == UserRole.SuperAdmin),
            _ => await _uow.UserRepository.GetByItemAsync(u => u.PhoneNumber == normalizedPhone)
        };
    }

    private static bool IsOtpMatch(string storedOtpHash, string providedOtp)
    {
        try
        {
            var providedHash = RegistrationOtpStore.HashOtp(providedOtp);
            var storedBytes = Convert.FromHexString(storedOtpHash);
            var providedBytes = Convert.FromHexString(providedHash);
            return CryptographicOperations.FixedTimeEquals(storedBytes, providedBytes);
        }
        catch (FormatException)
        {
            return false;
        }
    }

    private static UserDto BuildUserDto(User user) => new()
    {
        Id = user.Id,
        FirstName = user.FirstName,
        LastName = user.LastName,
        Email = user.Email,
        PhoneNumber = user.PhoneNumber,
        CountryCallingCode = user.CountryCallingCode,
        Role = user.Role
    };

    private static string? NormalizeOptional(string? value)
        => string.IsNullOrWhiteSpace(value) ? null : value.Trim();

    private static string GenerateNumericOtp(int digits = 6)
    {
        var otp = new char[digits];

        for (var i = 0; i < digits; i++)
        {
            var value = RandomNumberGenerator.GetInt32(0, 10);
            otp[i] = (char)('0' + value);
        }

        return new string(otp);
    }

    private static string? NormalizeCountryCallingCode(string? countryCallingCode)
    {
        if (string.IsNullOrWhiteSpace(countryCallingCode))
        {
            return null;
        }

        var digits = new string(countryCallingCode.Where(char.IsDigit).ToArray());
        return string.IsNullOrWhiteSpace(digits) ? null : digits;
    }

    private static string NormalizePhoneNumber(string phoneNumber, string? countryCallingCode = null)
    {
        var digits = new string(phoneNumber.Where(char.IsDigit).ToArray());
        if (string.IsNullOrWhiteSpace(digits))
        {
            return string.Empty;
        }

        var normalizedCountryCode = NormalizeCountryCallingCode(countryCallingCode);
        if (string.IsNullOrWhiteSpace(normalizedCountryCode))
        {
            return digits;
        }

        var nationalNumber = digits;

        if (nationalNumber.StartsWith("00", StringComparison.Ordinal))
        {
            nationalNumber = nationalNumber[2..];
        }

        if (nationalNumber.StartsWith(normalizedCountryCode, StringComparison.Ordinal))
        {
            nationalNumber = nationalNumber[normalizedCountryCode.Length..];
        }

        if (nationalNumber.Length > 0 && nationalNumber[0] == '0')
        {
            nationalNumber = nationalNumber[1..];
        }

        if (string.IsNullOrWhiteSpace(nationalNumber))
        {
            return string.Empty;
        }

        return $"{normalizedCountryCode}{nationalNumber}";
    }

    private static AuthDto BuildError(string message) => new()
    {
        Message = message,
        IsAuthenticated = false,
        RequiresVerification = false
    };

    private static AuthDto BuildVerificationError(string message) => new()
    {
        Message = message,
        IsAuthenticated = false,
        RequiresVerification = true
    };
}
