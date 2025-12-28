namespace Quizzy.Backend.Service.DTOs.QrCodes.Requests;

public record CreateQrCodeCrudDto(
    Guid SubjectId,
    Guid? PointOfSaleId = null,
    List<Guid>? StudentIds = null);


