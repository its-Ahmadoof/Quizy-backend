using FluentValidation;
using Quizzy.Backend.API.Common.Localization;
using Quizzy.Backend.API.DTOs.Users.Requests;

namespace Quizzy.Backend.API.Validation.Users;

public class CreateUserRequestValidator : AbstractValidator<CreateUserRequest>
{
    public CreateUserRequestValidator()
    {
        RuleFor(x => x.FirstName)
            .NotEmpty()
            .WithMessage(ValidationMessages.Required("First name"));

        RuleFor(x => x.LastName)
            .NotEmpty()
            .WithMessage(ValidationMessages.Required("Last name"));

        RuleFor(x => x.Email)
            .NotEmpty()
            .WithMessage(ValidationMessages.Required("Email"))
            .EmailAddress()
            .WithMessage(ValidationMessages.Invalid("Email"));

        RuleFor(x => x.CountryCallingCode)
            .NotEmpty().WithMessage(ValidationMessages.Required("Country calling code"))
            .MaximumLength(5).WithMessage(ValidationMessages.MaxLength("Country calling code", 5))
            .Matches(@"^\+?\d{1,4}$").WithMessage(ValidationMessages.Invalid("Country calling code"));

        RuleFor(x => x.PhoneNumber)
            .NotEmpty().WithMessage(ValidationMessages.Required("Phone number"))
            .MaximumLength(20).WithMessage(ValidationMessages.MaxLength("Phone number", 20));

        RuleFor(x => x.Password)
            .NotEmpty()
            .WithMessage(ValidationMessages.Required("Password"))
            .MinimumLength(6)
            .WithMessage(ValidationMessages.MinLength("Password", 6));

        RuleFor(x => x.Role)
            .IsInEnum()
            .WithMessage(ValidationMessages.Required("Role"));
    }
}

public class UpdateUserRequestValidator : AbstractValidator<UpdateUserRequest>
{
    public UpdateUserRequestValidator()
    {
        RuleFor(x => x.FirstName)
            .NotEmpty()
            .WithMessage(ValidationMessages.Required("First name"));

        RuleFor(x => x.LastName)
            .NotEmpty()
            .WithMessage(ValidationMessages.Required("Last name"));

        RuleFor(x => x.Email)
            .NotEmpty()
            .WithMessage(ValidationMessages.Required("Email"))
            .EmailAddress()
            .WithMessage(ValidationMessages.Invalid("Email"));

        RuleFor(x => x.CountryCallingCode)
            .MaximumLength(5).WithMessage(ValidationMessages.MaxLength("Country calling code", 5))
            .Matches(@"^\+?\d{1,4}$").WithMessage(ValidationMessages.Invalid("Country calling code"))
            .When(x => !string.IsNullOrWhiteSpace(x.CountryCallingCode));

        RuleFor(x => x.PhoneNumber)
            .MaximumLength(20).WithMessage(ValidationMessages.MaxLength("Phone number", 20))
            .When(x => !string.IsNullOrWhiteSpace(x.PhoneNumber));

        RuleFor(x => x.Password)
            .MinimumLength(6)
            .When(x => !string.IsNullOrWhiteSpace(x.Password))
            .WithMessage(ValidationMessages.MinLength("Password", 6));

        RuleFor(x => x.Role)
            .IsInEnum()
            .WithMessage(ValidationMessages.Required("Role"));
    }
}
