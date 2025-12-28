namespace Quizzy.Backend.Service.DTOs.QrCodes.Requests;

public record BulkCreateQrCodeDto(int Count, Guid SubjectId, Guid PointOfSaleId);





