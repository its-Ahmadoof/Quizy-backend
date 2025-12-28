namespace Quizzy.Backend.Service.DTOs.QrCodes.Requests;

public record UpdateQrCodeDto(
    Guid Id,
    Guid SubjectId,
    Guid? PointOfSaleId = null,
    List<Guid>? StudentIds = null);


