using Quizzy.Backend.Core.Entities;

namespace Quizzy.Backend.API.DTOs.QrCodes.Responses;

public record QrCodeResponse(
    Guid Id,
    string? Code,
    Guid SubjectId,
    Guid? PointOfSaleId,
    bool IsAssigned,
    Guid? AssignedStudentId)
{
    public static QrCodeResponse Transform(QrCode qrCode)
    {
        var assignedStudent = qrCode.StudentQrCodes.FirstOrDefault(sqc => sqc.DeletedAt == null);
        return new QrCodeResponse(
            qrCode.Id,
            qrCode.Code,
            qrCode.SubjectId,
            qrCode.PointOfSaleId,
            assignedStudent != null,
            assignedStudent?.StudentId
        );
    }
}





