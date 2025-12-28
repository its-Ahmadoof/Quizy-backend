using FluentValidation;
using Quizzy.Backend.Core.Entities;
using Quizzy.Backend.Core.Interfaces;
using Quizzy.Backend.Service.DTOs.Users.Requests;
using Quizzy.Backend.Service.Validation.Localization;
using Quizzy.Backend.Service.Validation.Utilities;

namespace Quizzy.Backend.Service.Validation.Validators.Users;

public class UpdateUserValidator : EntityExistenceValidator<UpdateUserDto, User>
{
    public UpdateUserValidator(IUnitOfWork uow)
        : base(uow, u => u.UserRepository, dto => dto.Id)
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
            .MaximumLength(5)
            .WithMessage(ValidationMessages.MaxLength("Country calling code", 5))
            .Matches(@"^\+?\d{1,4}$")
            .WithMessage(ValidationMessages.Invalid("Country calling code"))
            .When(x => !string.IsNullOrWhiteSpace(x.CountryCallingCode));

        RuleFor(x => x.PhoneNumber)
            .MaximumLength(20)
            .WithMessage(ValidationMessages.MaxLength("ؤپ?ؤپ?ؤپ?ؤ¯? ؤ¯?ؤپ?ؤپ?ؤ¯?ؤپ?ؤ¯?", 20))
            .When(x => !string.IsNullOrWhiteSpace(x.PhoneNumber));

        RuleFor(x => x.Password)
            .MinimumLength(6)
            .When(x => !string.IsNullOrWhiteSpace(x.Password))
            .WithMessage(ValidationMessages.MinLength("ؤپ?ؤپ?ؤپ?ؤ¯? ؤ¯?ؤپ?ؤپ?ؤ¯?ؤپ?ؤ¯?", 6));

        RuleFor(x => x.Role)
            .IsInEnum()
            .WithMessage(ValidationMessages.Required("ؤپ?ؤ¯?ؤ¯?ؤپ?ؤپ? ؤ¯?ؤپ?ؤ¯?ؤپ?ؤ¯?"));
    }
}
