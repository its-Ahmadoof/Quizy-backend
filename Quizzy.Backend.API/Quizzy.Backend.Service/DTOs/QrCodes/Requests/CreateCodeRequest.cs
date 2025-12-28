using Quizzy.Backend.Core.Enum;

namespace Quizzy.Backend.Service.DTOs.QrCodes.Requests;
public record CreateCodeRequest(string Code, QrType QrType, List<Guid> EntityIds, List<Guid> StudentIds);
public record UpdateCodeRequest(Guid Id, string Code, QrType QrType, List<Guid> EntityIds, List<Guid> StudentIds);
public record DeleteCodeRequest(Guid Id);