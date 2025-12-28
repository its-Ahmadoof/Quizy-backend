using FluentValidation;
using Quizzy.Backend.API.Common.Localization;
using Quizzy.Backend.API.DTOs.Teachers.Requests;

namespace Quizzy.Backend.API.Validation.Teachers;

public class TeacherRequestValidator : AbstractValidator<TeacherRequest>
{
    public TeacherRequestValidator()
    {
        RuleFor(x => x.FirstName)
            .NotEmpty()
            .WithMessage(ValidationMessages.Required("الاسم الأول"));

        RuleFor(x => x.LastName)
            .NotEmpty()
            .WithMessage(ValidationMessages.Required("اسم العائلة"));

        RuleFor(x => x.PhoneNumber)
            .NotEmpty()
            .WithMessage(ValidationMessages.Required("رقم الجوال"));

        RuleFor(x => x.ClassSubjects)
            .NotEmpty()
            .WithMessage(ValidationMessages.ListNotEmpty("مادة للمدرس"));

        RuleForEach(x => x.ClassSubjects)
            .SetValidator(new TeacherClassSubjectRequestValidator());
    }
}

public class TeacherClassSubjectRequestValidator : AbstractValidator<TeacherClassSubjectRequest>
{
    public TeacherClassSubjectRequestValidator()
    {
        RuleFor(x => x.SubjectId)
            .NotEmpty()
            .WithMessage(ValidationMessages.Required("معرّف المادة"));

        RuleFor(x => x.ClassId)
            .NotEmpty()
            .WithMessage(ValidationMessages.Required("معرّف الصف"));
    }
}
