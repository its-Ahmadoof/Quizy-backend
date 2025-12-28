namespace Quizzy.Backend.API.DTOs.QrCodes.Requests;

public record UpdateQrCodeRequest(
    Guid Id,
    Guid SubjectId,
    Guid? PointOfSaleId = null,
    List<Guid>? StudentIds = null);


