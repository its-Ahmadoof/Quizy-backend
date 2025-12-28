namespace Quizzy.Backend.API.DTOs.QrCodes.Requests;

public record LinkQrCodeToStudentsRequest(
    Guid QrCodeId,
    List<Guid> StudentIds);


