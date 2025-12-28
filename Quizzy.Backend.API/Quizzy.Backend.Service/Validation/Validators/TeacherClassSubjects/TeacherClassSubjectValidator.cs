using FluentValidation;
using Quizzy.Backend.Service.DTOs.Teachers.Requests;
using Quizzy.Backend.Service.Validation.Localization;

namespace Quizzy.Backend.Service.Validation.Validators.TeacherClassSubjects;

public class TeacherClassSubjectValidator : AbstractValidator<TeacherClassSubjectDto>
{
    public TeacherClassSubjectValidator()
    {
        RuleFor(x => x.SubjectId)
            .NotEmpty()
            .WithMessage(ValidationMessages.Required("معرّف المادة"));

        RuleFor(x => x.ClassId)
            .NotEmpty()
            .WithMessage(ValidationMessages.Required("معرّف الصف"));
    }
}
