using FluentValidation;
using Quizzy.Backend.API.Common.Localization;
using Quizzy.Backend.API.DTOs.QrCodes.Requests;

namespace Quizzy.Backend.API.Validation.QrCodes;

public class CreateQrCodeRequestValidator : AbstractValidator<CreateQrCodeRequest>
{
    public CreateQrCodeRequestValidator()
    {
        RuleFor(x => x.SubjectId)
            .NotEmpty()
            .WithMessage(ValidationMessages.Required("معرّف المادة"));

        RuleFor(x => x.PointOfSaleId)
            .NotEmpty()
            .WithMessage(ValidationMessages.Required("معرّف نقطة البيع"));
    }
}

public class BulkCreateQrCodeRequestValidator : AbstractValidator<BulkCreateQrCodeRequest>
{
    public BulkCreateQrCodeRequestValidator()
    {
        RuleFor(x => x.Count)
            .InclusiveBetween(1, 1000)
            .WithMessage(ValidationMessages.MustBeBetween("عدد الأكواد", 1, 1000));

        RuleFor(x => x.SubjectId)
            .NotEmpty()
            .WithMessage(ValidationMessages.Required("معرّف المادة"));

        RuleFor(x => x.PointOfSaleId)
            .NotEmpty()
            .WithMessage(ValidationMessages.Required("معرّف نقطة البيع"));
    }
}

public class AssignQrCodeToStudentRequestValidator : AbstractValidator<AssignQrCodeToStudentRequest>
{
    public AssignQrCodeToStudentRequestValidator()
    {
        RuleFor(x => x.QrCodeId)
            .NotEmpty()
            .WithMessage(ValidationMessages.Required("معرّف رمز الاستجابة"));

        RuleFor(x => x.StudentId)
            .NotEmpty()
            .WithMessage(ValidationMessages.Required("معرّف الطالب"));
    }
}

public class LinkQrCodeToStudentsRequestValidator : AbstractValidator<LinkQrCodeToStudentsRequest>
{
    public LinkQrCodeToStudentsRequestValidator()
    {
        RuleFor(x => x.QrCodeId)
            .NotEmpty()
            .WithMessage(ValidationMessages.Required("معرّف رمز الاستجابة"));

        RuleFor(x => x.StudentIds)
            .NotEmpty()
            .WithMessage(ValidationMessages.ListNotEmpty("طالب"))
            .Must(ids => ids.All(id => id != Guid.Empty))
            .WithMessage(ValidationMessages.Invalid("معرّف الطالب"));
    }
}

public class CreateQrCodeCrudRequestValidator : AbstractValidator<CreateQrCodeCrudRequest>
{
    public CreateQrCodeCrudRequestValidator()
    {
        RuleFor(x => x.SubjectId)
            .NotEmpty()
            .WithMessage(ValidationMessages.Required("معرّف المادة"));

        RuleFor(x => x.PointOfSaleId)
            .Must(id => !id.HasValue || id.Value != Guid.Empty)
            .WithMessage(ValidationMessages.Invalid("معرّف نقطة البيع"));

        RuleFor(x => x.StudentIds)
            .Must(ids => ids is null || ids.Count == 0 || ids.All(id => id != Guid.Empty))
            .WithMessage(ValidationMessages.Invalid("معرّف الطالب"));
    }
}

public class UpdateQrCodeRequestValidator : AbstractValidator<UpdateQrCodeRequest>
{
    public UpdateQrCodeRequestValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty()
            .WithMessage(ValidationMessages.Required("معرّف رمز الاستجابة"));

        RuleFor(x => x.SubjectId)
            .NotEmpty()
            .WithMessage(ValidationMessages.Required("معرّف المادة"));

        RuleFor(x => x.PointOfSaleId)
            .Must(id => !id.HasValue || id.Value != Guid.Empty)
            .WithMessage(ValidationMessages.Invalid("معرّف نقطة البيع"));

        RuleFor(x => x.StudentIds)
            .Must(ids => ids is null || ids.Count == 0 || ids.All(id => id != Guid.Empty))
            .WithMessage(ValidationMessages.Invalid("معرّف الطالب"));
    }
}
