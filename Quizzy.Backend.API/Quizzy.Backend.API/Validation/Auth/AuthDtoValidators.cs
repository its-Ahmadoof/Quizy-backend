using FluentValidation;
using Quizzy.Backend.API.Common.Localization;
using Quizzy.Backend.Core.Enum;
using Quizzy.Backend.Service.AuthServices.Dtos;

namespace Quizzy.Backend.API.Validation.Auth;

public class RegisterDtoValidator : AbstractValidator<RegisterDto>
{
    public RegisterDtoValidator()
    {
        RuleFor(x => x.FirstName)
            .NotEmpty().WithMessage(ValidationMessages.Required("الاسم الأول"))
            .MaximumLength(50).WithMessage(ValidationMessages.MaxLength("الاسم الأول", 50));

        RuleFor(x => x.LastName)
            .NotEmpty().WithMessage(ValidationMessages.Required("اسم العائلة"))
            .MaximumLength(50).WithMessage(ValidationMessages.MaxLength("اسم العائلة", 50));

        RuleFor(x => x.PhoneNumber)
            .NotEmpty().WithMessage(ValidationMessages.Required("رقم الجوال"))
            .MaximumLength(20).WithMessage(ValidationMessages.MaxLength("رقم الجوال", 20));

        RuleFor(x => x.Email)
            .EmailAddress().WithMessage(ValidationMessages.Invalid("البريد الإلكتروني"))
            .When(x => !string.IsNullOrWhiteSpace(x.Email));

        RuleFor(x => x.Password)
            .NotEmpty().WithMessage(ValidationMessages.Required("كلمة المرور"))
            .MinimumLength(8).WithMessage(ValidationMessages.MinLength("كلمة المرور", 8))
            .Matches(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[\W_]).{8,}$")
            .WithMessage("كلمة المرور يجب أن تحتوي على أحرف كبيرة وصغيرة ورقم ورمز خاص واحد على الأقل.");

        RuleFor(x => x.Role)
            .IsInEnum()
            .WithMessage(ValidationMessages.Invalid("الدور"));

        RuleFor(x => x.CountryCallingCode)
            .NotEmpty().WithMessage(ValidationMessages.Required("Country calling code"))
            .MaximumLength(5).WithMessage(ValidationMessages.MaxLength("Country calling code", 5))
            .Matches(@"^\+?\d{1,4}$").WithMessage(ValidationMessages.Invalid("Country calling code"));
    }
}

public class LogInDtoValidator : AbstractValidator<LogInDto>
{
    public LogInDtoValidator()
    {
        RuleFor(x => x.PhoneNumber)
            .NotEmpty().WithMessage(ValidationMessages.Required("رقم الجوال"))
            .MaximumLength(20).WithMessage(ValidationMessages.MaxLength("رقم الجوال", 20));

        RuleFor(x => x.Password)
            .NotEmpty().WithMessage(ValidationMessages.Required("كلمة المرور"))
            .MinimumLength(6).WithMessage(ValidationMessages.MinLength("كلمة المرور", 6));

        RuleFor(x => x.CountryCallingCode)
            .MaximumLength(5).WithMessage(ValidationMessages.MaxLength("Country calling code", 5))
            .Matches(@"^\+?\d{1,4}$").WithMessage(ValidationMessages.Invalid("Country calling code"))
            .When(x => !string.IsNullOrWhiteSpace(x.CountryCallingCode));
    }
}

public class VerifyOtpDtoValidator : AbstractValidator<VerifyOtpDto>
{
    public VerifyOtpDtoValidator()
    {
        RuleFor(x => x.PhoneNumber)
            .NotEmpty().WithMessage(ValidationMessages.Required("رقم الجوال"))
            .MaximumLength(20).WithMessage(ValidationMessages.MaxLength("رقم الجوال", 20));

        RuleFor(x => x.OtpCode)
            .NotEmpty().WithMessage(ValidationMessages.Required("رمز التحقق"))
            .Length(4, 6).WithMessage(ValidationMessages.MustBeBetween("رمز التحقق", 4, 6))
            .Matches(@"^\d+$").WithMessage("رمز التحقق يجب أن يحتوي على أرقام فقط.");

        RuleFor(x => x.CountryCallingCode)
            .MaximumLength(5).WithMessage(ValidationMessages.MaxLength("Country calling code", 5))
            .Matches(@"^\+?\d{1,4}$").WithMessage(ValidationMessages.Invalid("Country calling code"))
            .When(x => !string.IsNullOrWhiteSpace(x.CountryCallingCode));
    }
}

public class ForgotPasswordRequestDtoValidator : AbstractValidator<ForgotPasswordRequestDto>
{
    public ForgotPasswordRequestDtoValidator()
    {
        RuleFor(x => x.PhoneNumber)
            .NotEmpty().WithMessage(ValidationMessages.Required("رقم الجوال"))
            .Length(6, 20).WithMessage(ValidationMessages.MustBeBetween("رقم الجوال", 6, 20));

        RuleFor(x => x.CountryCallingCode)
            .MaximumLength(5).WithMessage(ValidationMessages.MaxLength("Country calling code", 5))
            .Matches(@"^\+?\d{1,4}$").WithMessage(ValidationMessages.Invalid("Country calling code"))
            .When(x => !string.IsNullOrWhiteSpace(x.CountryCallingCode));
    }
}

public class ResetPasswordDtoValidator : AbstractValidator<ResetPasswordDto>
{
    public ResetPasswordDtoValidator()
    {
        RuleFor(x => x.OtpCode)
            .NotEmpty().WithMessage(ValidationMessages.Required("رمز التحقق"))
            .Length(4, 6).WithMessage(ValidationMessages.MustBeBetween("رمز التحقق", 4, 6));

        RuleFor(x => x.NewPassword)
            .NotEmpty().WithMessage(ValidationMessages.Required("كلمة المرور الجديدة"))
            .MinimumLength(6).WithMessage(ValidationMessages.MinLength("كلمة المرور الجديدة", 6));
    }
}

public class ChangePasswordDtoValidator : AbstractValidator<ChangePasswordDto>
{
    public ChangePasswordDtoValidator()
    {
        RuleFor(x => x.OldPassword)
            .NotEmpty().WithMessage(ValidationMessages.Required("كلمة المرور الحالية"))
            .MinimumLength(6).WithMessage(ValidationMessages.MinLength("كلمة المرور الحالية", 6));

        RuleFor(x => x.NewPassword)
            .NotEmpty().WithMessage(ValidationMessages.Required("كلمة المرور الجديدة"))
            .MinimumLength(6).WithMessage(ValidationMessages.MinLength("كلمة المرور الجديدة", 6));
    }
}

public class UpdateProfileDtoValidator : AbstractValidator<UpdateProfileDto>
{
    public UpdateProfileDtoValidator()
    {
        RuleFor(x => x.FirstName)
            .MaximumLength(100).WithMessage(ValidationMessages.MaxLength("الاسم الأول", 100))
            .When(x => !string.IsNullOrWhiteSpace(x.FirstName));

        RuleFor(x => x.LastName)
            .MaximumLength(100).WithMessage(ValidationMessages.MaxLength("اسم العائلة", 100))
            .When(x => !string.IsNullOrWhiteSpace(x.LastName));

        RuleFor(x => x.Email)
            .EmailAddress().WithMessage(ValidationMessages.Invalid("البريد الإلكتروني"))
            .MaximumLength(256).WithMessage(ValidationMessages.MaxLength("البريد الإلكتروني", 256))
            .When(x => !string.IsNullOrWhiteSpace(x.Email));
    }
}
