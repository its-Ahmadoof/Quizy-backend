using FluentValidation;
using Quizzy.Backend.Core.Interfaces;
using Quizzy.Backend.Service.DTOs.Teachers.Requests;
using Quizzy.Backend.Service.Validation.Localization;
using Quizzy.Backend.Service.Validation.Validators.TeacherClassSubjects;

namespace Quizzy.Backend.Service.Validation.Validators.Teachers;

public class CreateTeacherValidator : AbstractValidator<CreateTeacherDto>
{
    public CreateTeacherValidator(IUnitOfWork uow)
    {
        RuleFor(x => x.FirstName)
           .NotEmpty()
           .WithMessage(ValidationMessages.Required("الاسم الأول"));

        RuleFor(x => x.PhoneNumber)
            .MaximumLength(15)
            .WithMessage(ValidationMessages.MaxLength("رقم الجوال", 15));

        RuleFor(x => x.Description)
            .MaximumLength(500)
            .WithMessage(ValidationMessages.MaxLength("الوصف", 500));

        RuleFor(x => x.ClassSubjects)
            .NotNull()
            .WithMessage("يجب تحديد المواد والفصول التي يدرسها المعلم.")
            .Must(cs => cs.Count > 0)
            .WithMessage(ValidationMessages.ListNotEmpty("مادة"));

        RuleForEach(x => x.ClassSubjects)
            .SetValidator(new TeacherClassSubjectValidator());

        RuleForEach(x => x.ClassSubjects)
            .MustAsync(async (classSubject, cancellation) =>
            {
                var dbClassSubject = await uow.ClassSubjectRepository
                    .GetByItemAsync(cs => cs.ClassId == classSubject.ClassId && cs.SubjectId == classSubject.SubjectId);
                return dbClassSubject != null;
            })
            .WithMessage("المادة والفصل المحددان غير مرتبطين بالنظام.");
    }
}
