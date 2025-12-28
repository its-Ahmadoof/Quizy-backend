namespace Quizzy.Backend.API.DTOs.QrCodes.Requests;

public record BulkCreateQrCodeRequest(int Count, Guid SubjectId, Guid PointOfSaleId);





