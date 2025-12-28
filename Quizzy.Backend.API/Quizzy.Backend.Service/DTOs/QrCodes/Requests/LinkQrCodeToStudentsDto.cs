namespace Quizzy.Backend.Service.DTOs.QrCodes.Requests;

public record LinkQrCodeToStudentsDto(
    Guid QrCodeId,
    List<Guid> StudentIds);


