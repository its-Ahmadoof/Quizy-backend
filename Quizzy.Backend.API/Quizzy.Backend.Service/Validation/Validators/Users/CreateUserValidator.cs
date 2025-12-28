using FluentValidation;
using Quizzy.Backend.Service.DTOs.Users.Requests;
using Quizzy.Backend.Service.Validation.Localization;

namespace Quizzy.Backend.Service.Validation.Validators.Users;

public class CreateUserValidator : AbstractValidator<CreateUserDto>
{
    public CreateUserValidator()
    {
        RuleFor(x => x.FirstName)
            .NotEmpty()
            .WithMessage(ValidationMessages.Required("ؤ¯?ؤ¯?ؤپ? ؤ¯?ؤپ?ؤپ?ؤ¯?ؤ¯?ؤ¯?ؤ¯?ؤپ?"));

        RuleFor(x => x.LastName)
            .NotEmpty()
            .WithMessage(ValidationMessages.Required("ؤ¯?ؤ¯?ؤپ? ؤ¯?ؤپ?ؤپ?ؤ¯?ؤ¯?ؤ¯?ؤ¯?ؤپ?"));

        RuleFor(x => x.Email)
            .NotEmpty()
            .WithMessage(ValidationMessages.Required("ؤ¯?ؤپ?ؤ¯?ؤ¯?ؤپ?ؤ¯? ؤ¯?ؤپ?ؤ¯?ؤپ?ؤپ?ؤ¯?ؤ¯?ؤپ?ؤپ?ؤپ?"))
            .EmailAddress()
            .WithMessage(ValidationMessages.Invalid("ؤ¯?ؤپ?ؤ¯?ؤ¯?ؤپ?ؤ¯? ؤ¯?ؤپ?ؤ¯?ؤپ?ؤپ?ؤ¯?ؤ¯?ؤپ?ؤپ?ؤپ?"));

        RuleFor(x => x.CountryCallingCode)
            .NotEmpty()
            .WithMessage(ValidationMessages.Required("Country calling code"))
            .MaximumLength(5)
            .WithMessage(ValidationMessages.MaxLength("Country calling code", 5))
            .Matches(@"^\+?\d{1,4}$")
            .WithMessage(ValidationMessages.Invalid("Country calling code"));

        RuleFor(x => x.PhoneNumber)
            .NotEmpty()
            .WithMessage(ValidationMessages.Required("ؤپ?ؤپ?ؤپ?ؤ¯? ؤ¯?ؤپ?ؤپ?ؤ¯?ؤپ?ؤ¯?"))
            .MaximumLength(20)
            .WithMessage(ValidationMessages.MaxLength("ؤپ?ؤپ?ؤپ?ؤ¯? ؤ¯?ؤپ?ؤپ?ؤ¯?ؤپ?ؤ¯?", 20));

        RuleFor(x => x.Password)
          .NotEmpty()
          .WithMessage(ValidationMessages.Required("ؤپ?ؤپ?ؤپ?ؤ¯? ؤ¯?ؤپ?ؤپ?ؤ¯?ؤپ?ؤ¯?"))
          .MinimumLength(6)
          .WithMessage(ValidationMessages.MinLength("ؤپ?ؤپ?ؤپ?ؤ¯? ؤ¯?ؤپ?ؤپ?ؤ¯?ؤپ?ؤ¯?", 6));

        RuleFor(x => x.Role)
            .IsInEnum()
            .WithMessage(ValidationMessages.Required("ؤپ?ؤ¯?ؤ¯?ؤپ?ؤپ? ؤ¯?ؤپ?ؤ¯?ؤپ?ؤ¯?"));
    }
}
