using Quizzy.Backend.Core.Common;
using Quizzy.Backend.Core.DTOs;
using Quizzy.Backend.Core.Entities;
using Quizzy.Backend.Service.DTOs.Classes.Requests;
using Quizzy.Backend.Service.DTOs.QrCodes.Requests;

namespace Quizzy.Backend.Service.IServices;
public interface IQrCodeService
{
    Task<Result<PagedResult<QrCode>>> GetAllAsync(PaginationParameter paginationParameter,
    Guid? pointOfSaleId = null,
    Guid? subjectId = null,
    CancellationToken ct = default);
    Task<Result<IEnumerable<QrCode>>> GetAllAsync(CancellationToken ct = default);
    Task<Result<QrCode>> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<Guid> AddAsync(CreateCodeRequest createCodeRequest);
    Task<Guid> UpdateAsync(UpdateCodeRequest updateCodeRequest);
    Task DeleteAsync(DeleteCodeRequest deleteCodeRequest);
    
    // New methods for restricted QR code operations
    Task<Result<QrCode>> CreateQrCodeAsync(CreateQrCodeDto createQrCodeDto, CancellationToken ct = default);
    Task<Result<IEnumerable<QrCode>>> BulkCreateQrCodesAsync(BulkCreateQrCodeDto bulkCreateQrCodeDto, CancellationToken ct = default);
    Task<Result<StudentQrCode>> AssignQrCodeToStudentAsync(AssignQrCodeToStudentDto assignDto, CancellationToken ct = default);
    
    // CRUD methods with auto-generated Code
    Task<Result<QrCode>> CreateQrCodeCrudAsync(CreateQrCodeCrudDto createDto, CancellationToken ct = default);
    Task<Result<QrCode>> UpdateQrCodeCrudAsync(UpdateQrCodeDto updateDto, CancellationToken ct = default);
    Task<Result<bool>> DeleteQrCodeCrudAsync(Guid id, CancellationToken ct = default);
    Task<Result<IEnumerable<StudentQrCode>>> LinkQrCodeToStudentsAsync(LinkQrCodeToStudentsDto linkDto, CancellationToken ct = default);
}
