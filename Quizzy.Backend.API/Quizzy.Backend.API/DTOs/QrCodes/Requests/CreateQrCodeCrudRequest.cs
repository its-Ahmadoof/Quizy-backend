namespace Quizzy.Backend.API.DTOs.QrCodes.Requests;

public record CreateQrCodeCrudRequest(
    Guid SubjectId,
    Guid? PointOfSaleId = null,
    List<Guid>? StudentIds = null);


