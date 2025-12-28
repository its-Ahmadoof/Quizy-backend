using Quizzy.Backend.Core.Common;
using Quizzy.Backend.Core.Constant;
using Quizzy.Backend.Core.DTOs;
using Quizzy.Backend.Core.Entities;
using Quizzy.Backend.Core.Enum;
using Quizzy.Backend.Core.Interfaces;
using Quizzy.Backend.Infrastructure.Persistence;
using Quizzy.Backend.Infrastructure.Specifications;
using Quizzy.Backend.Service.DTOs.QrCodes.Requests;
using Quizzy.Backend.Service.IServices;
using Quizzy.Backend.Service.Validation.BaseValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Quizzy.Backend.Service.Services;
public class QrCodeService(IUnitOfWork uow, IValidationService validator) : IQrCodeService
{
    public async Task<Guid> AddAsync(CreateCodeRequest createCodeRequest)
    {
        var code = new QrCode()
        {
            Id = Guid.NewGuid(),
            Code = createCodeRequest.Code,
            EntityIds = createCodeRequest.EntityIds,
            QrCodeType = createCodeRequest.QrType,
        };

        if (createCodeRequest.StudentIds != null && createCodeRequest.StudentIds.Count != 0)
        {
            var studentQrCodes = new List<StudentQrCode>();
            studentQrCodes = createCodeRequest.StudentIds.Select(x => new StudentQrCode()
            {
                StudentId = x,
                QrCodeId = code.Id
            }).ToList();

            code.StudentQrCodes = studentQrCodes;
        }

        await uow.QrCodeRepository.AddAsync(code);
        await uow.CompleteAsync();
        return code.Id;
    }

    public async Task DeleteAsync(DeleteCodeRequest deleteCodeRequest)
    {
        var qrCode = await uow.QrCodeRepository.GetByIdAsync(deleteCodeRequest.Id);

        await uow.QrCodeRepository.DeleteAsync(qrCode);

    }

    public async Task<Result<PagedResult<QrCode>>> GetAllAsync(
        PaginationParameter paginationParameter,
        Guid? pointOfSaleId = null,
        Guid? subjectId = null,
        CancellationToken ct = default)
    {
        try
        {
            var spec = new BaseSpecification<QrCode>()
                .Paginate(paginationParameter.Page, paginationParameter.PerPage);

            var hasFilter = false;

            if (pointOfSaleId.HasValue)
            {
                hasFilter = true;
                spec.Where(x => x.PointOfSaleId == pointOfSaleId.Value);
            }

            if (subjectId.HasValue)
            {
                hasFilter = true;
                spec.Where(x => x.EntityIds.Contains(subjectId.Value));
            }

            if (!hasFilter)
            {
                spec.UseCache(CacheKeys<QrCode>.All);
            }

            return Result<PagedResult<QrCode>>.Success(await uow.QrCodeRepository.PagedListAsync(spec, ct));
        }
        catch (Exception ex)
        {

            return Result<PagedResult<QrCode>>.Failure(ex.Message);
        }
    }

    public async Task<Result<IEnumerable<QrCode>>> GetAllAsync(CancellationToken ct = default)
    {
        try
        {
            var spec = new BaseSpecification<QrCode>()
                .Include(x => x.StudentQrCodes)
                .ThenInclude(x => x.StudentQrCodes, x => x.Student)
                .UseCache(CacheKeys<QrCode>.All);

            var questions = await uow.QrCodeRepository.ListAsync(spec, ct);
            return Result<IEnumerable<QrCode>>.Success(questions);
        }
        catch (Exception ex)
        {
            return Result<IEnumerable<QrCode>>.Failure(ex.Message);
        }
    }

    public async Task<Result<QrCode>> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        var spec = new BaseSpecification<QrCode>(x => x.Id == id)
             .Include(x => x.StudentQrCodes)
                .ThenInclude(x => x.StudentQrCodes, x => x.Student)
                .UseCache(CacheKeys<QrCode>.All);


        var dbQestion = await uow.QrCodeRepository.GetBySpecAsync(spec, ct);

        return dbQestion is null
            ? Result<QrCode>.Failure("Teacher not found")
            : Result<QrCode>.Success(dbQestion);
    }

    public async Task<Guid> UpdateAsync(UpdateCodeRequest updateCodeRequest)
    {
        var code = await uow.QrCodeRepository.GetByIdAsync(updateCodeRequest.Id);

        code.Code = updateCodeRequest.Code;
        code.EntityIds = updateCodeRequest.EntityIds;
        code.QrCodeType = updateCodeRequest.QrType;

        var studentQrCodes = new List<StudentQrCode>();
        if (updateCodeRequest.StudentIds != null && updateCodeRequest.StudentIds.Count != 0)
        {

            studentQrCodes = updateCodeRequest.StudentIds.Select(x => new StudentQrCode()
            {
                StudentId = x,
                QrCodeId = code.Id
            }).ToList();


        }
        code.StudentQrCodes = studentQrCodes;
        await uow.QrCodeRepository.UpdateAsync(code);
        await uow.CompleteAsync();
        return code.Id;
    }

    /// <summary>
    /// Generates a unique QR code string
    /// </summary>
    private async Task<string> GenerateUniqueQrCodeAsync(CancellationToken ct = default)
    {
        const int maxAttempts = 10;
        int attempts = 0;
        
        while (attempts < maxAttempts)
        {
            // Generate a random 16-character alphanumeric code
            var code = GenerateRandomCode();
            
            // Check if code already exists
            var existingQrCode = await uow.QrCodeRepository.GetByItemAsync(
                qc => qc.Code == code && qc.DeletedAt == null);
            
            if (existingQrCode == null)
            {
                return code;
            }
            
            attempts++;
        }
        
        throw new InvalidOperationException("Unable to generate unique QR code after multiple attempts");
    }

    /// <summary>
    /// Generates a random alphanumeric code
    /// </summary>
    private static string GenerateRandomCode(int length = 16)
    {
        const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
        var random = new Random();
        return new string(Enumerable.Repeat(chars, length)
            .Select(s => s[random.Next(s.Length)]).ToArray());
    }

    public async Task<Result<QrCode>> CreateQrCodeAsync(CreateQrCodeDto createQrCodeDto, CancellationToken ct = default)
    {
        try
        {
            // Validate subject exists
            var subject = await uow.SubjectRepository.GetByIdAsync(createQrCodeDto.SubjectId);
            if (subject == null)
            {
                return Result<QrCode>.Failure("Subject not found");
            }

            // Validate point of sale exists
            var pointOfSale = await uow.PointOfSaleRepository.GetByIdAsync(createQrCodeDto.PointOfSaleId);
            if (pointOfSale == null)
            {
                return Result<QrCode>.Failure("Point of sale not found");
            }

            // Generate unique QR code
            var code = await GenerateUniqueQrCodeAsync(ct);

            // Create QR code entity
            var qrCode = new QrCode
            {
                Id = Guid.NewGuid(),
                Code = code,
                QrCodeType = QrType.Subject,
                EntityIds = new List<Guid> { createQrCodeDto.SubjectId },
                PointOfSaleId = createQrCodeDto.PointOfSaleId
            };

            await uow.QrCodeRepository.AddAsync(qrCode);
            await uow.CompleteAsync(ct);

            return Result<QrCode>.Success(qrCode);
        }
        catch (Exception ex)
        {
            return Result<QrCode>.Failure(ex.Message);
        }
    }

    public async Task<Result<IEnumerable<QrCode>>> BulkCreateQrCodesAsync(BulkCreateQrCodeDto bulkCreateQrCodeDto, CancellationToken ct = default)
    {
        try
        {
            if (bulkCreateQrCodeDto.Count <= 0 || bulkCreateQrCodeDto.Count > 1000)
            {
                return Result<IEnumerable<QrCode>>.Failure("Count must be between 1 and 1000");
            }

            // Validate subject exists
            var subject = await uow.SubjectRepository.GetByIdAsync(bulkCreateQrCodeDto.SubjectId);
            if (subject == null)
            {
                return Result<IEnumerable<QrCode>>.Failure("Subject not found");
            }

            // Validate point of sale exists
            var pointOfSale = await uow.PointOfSaleRepository.GetByIdAsync(bulkCreateQrCodeDto.PointOfSaleId);
            if (pointOfSale == null)
            {
                return Result<IEnumerable<QrCode>>.Failure("Point of sale not found");
            }

            var qrCodes = new List<QrCode>();

            for (int i = 0; i < bulkCreateQrCodeDto.Count; i++)
            {
                var code = await GenerateUniqueQrCodeAsync(ct);
                var qrCode = new QrCode
                {
                    Id = Guid.NewGuid(),
                    Code = code,
                    QrCodeType = QrType.Subject,
                    EntityIds = new List<Guid> { bulkCreateQrCodeDto.SubjectId },
                    PointOfSaleId = bulkCreateQrCodeDto.PointOfSaleId
                };

                qrCodes.Add(qrCode);
                await uow.QrCodeRepository.AddAsync(qrCode);
            }

            await uow.CompleteAsync(ct);

            return Result<IEnumerable<QrCode>>.Success(qrCodes);
        }
        catch (Exception ex)
        {
            return Result<IEnumerable<QrCode>>.Failure(ex.Message);
        }
    }

    public async Task<Result<StudentQrCode>> AssignQrCodeToStudentAsync(AssignQrCodeToStudentDto assignDto, CancellationToken ct = default)
    {
        try
        {
            // Validate QR code exists
            var qrCode = await uow.QrCodeRepository.GetByIdAsync(assignDto.QrCodeId);
            if (qrCode == null)
            {
                return Result<StudentQrCode>.Failure("QR code not found");
            }

            // Validate student exists
            var student = await uow.StudentRepository.GetByIdAsync(assignDto.StudentId);
            if (student == null)
            {
                return Result<StudentQrCode>.Failure("Student not found");
            }

            // Check if QR code is already assigned to a student
            var existingAssignment = await uow.StudentQrCodeRepository.GetByItemAsync(
                sqc => sqc.QrCodeId == assignDto.QrCodeId && sqc.DeletedAt == null);

            if (existingAssignment != null)
            {
                return Result<StudentQrCode>.Failure("QR code is already assigned to a student");
            }

            // Create assignment
            var studentQrCode = new StudentQrCode
            {
                Id = Guid.NewGuid(),
                QrCodeId = assignDto.QrCodeId,
                StudentId = assignDto.StudentId
            };

            await uow.StudentQrCodeRepository.AddAsync(studentQrCode);
            await uow.CompleteAsync(ct);

            return Result<StudentQrCode>.Success(studentQrCode);
        }
        catch (Exception ex)
        {
            return Result<StudentQrCode>.Failure(ex.Message);
        }
    }

    public async Task<Result<QrCode>> CreateQrCodeCrudAsync(CreateQrCodeCrudDto createDto, CancellationToken ct = default)
    {
        try
        {
            // Validate subject exists
            var subject = await uow.SubjectRepository.GetByIdAsync(createDto.SubjectId);
            if (subject == null)
            {
                return Result<QrCode>.Failure("Subject not found");
            }

            // Validate point of sale exists if provided
            if (createDto.PointOfSaleId.HasValue)
            {
                var pointOfSale = await uow.PointOfSaleRepository.GetByIdAsync(createDto.PointOfSaleId.Value);
                if (pointOfSale == null)
                {
                    return Result<QrCode>.Failure("Point of sale not found");
                }
            }

            // Generate unique QR code
            var code = await GenerateUniqueQrCodeAsync(ct);

            // Create QR code entity
            var qrCode = new QrCode
            {
                Id = Guid.NewGuid(),
                Code = code,
                QrCodeType = QrType.Subject,
                EntityIds = new List<Guid> { createDto.SubjectId },
                PointOfSaleId = createDto.PointOfSaleId
            };

            // Link student if provided (one student per QR code constraint)
            if (createDto.StudentIds != null && createDto.StudentIds.Count > 0)
            {
                // Only use the first student in the list due to one-student-per-QR-code constraint
                var studentId = createDto.StudentIds.First();
                
                // Validate student exists
                var student = await uow.StudentRepository.GetByIdAsync(studentId);
                if (student == null)
                {
                    return Result<QrCode>.Failure($"Student with ID {studentId} not found");
                }

                // Create student-QR code link
                var studentQrCode = new StudentQrCode
                {
                    Id = Guid.NewGuid(),
                    QrCodeId = qrCode.Id,
                    StudentId = studentId
                };

                qrCode.StudentQrCodes = new List<StudentQrCode> { studentQrCode };
            }

            await uow.QrCodeRepository.AddAsync(qrCode);
            await uow.CompleteAsync(ct);

            return Result<QrCode>.Success(qrCode);
        }
        catch (Exception ex)
        {
            return Result<QrCode>.Failure(ex.Message);
        }
    }

    public async Task<Result<QrCode>> UpdateQrCodeCrudAsync(UpdateQrCodeDto updateDto, CancellationToken ct = default)
    {
        try
        {
            // Get existing QR code
            var qrCode = await uow.QrCodeRepository.GetByIdAsync(updateDto.Id);
            if (qrCode == null)
            {
                return Result<QrCode>.Failure("QR code not found");
            }

            // Validate subject exists
            var subject = await uow.SubjectRepository.GetByIdAsync(updateDto.SubjectId);
            if (subject == null)
            {
                return Result<QrCode>.Failure("Subject not found");
            }

            // Validate point of sale exists if provided
            if (updateDto.PointOfSaleId.HasValue)
            {
                var pointOfSale = await uow.PointOfSaleRepository.GetByIdAsync(updateDto.PointOfSaleId.Value);
                if (pointOfSale == null)
                {
                    return Result<QrCode>.Failure("Point of sale not found");
                }
                qrCode.PointOfSaleId = updateDto.PointOfSaleId.Value;
            }
            else
            {
                qrCode.PointOfSaleId = null;
            }

            // Update subject
            qrCode.EntityIds = new List<Guid> { updateDto.SubjectId };

            // Handle student links (one student per QR code constraint)
            if (updateDto.StudentIds != null)
            {
                // Remove existing assignments (soft delete)
                var existingAssignments = await uow.StudentQrCodeRepository.ListAsync(
                    new BaseSpecification<StudentQrCode>(sqc => sqc.QrCodeId == qrCode.Id && sqc.DeletedAt == null), ct);
                
                foreach (var existing in existingAssignments)
                {
                    await uow.StudentQrCodeRepository.DeleteAsync(existing);
                }

                // Add new assignment (only first student in list due to one-student-per-QR-code constraint)
                if (updateDto.StudentIds.Count > 0)
                {
                    var studentId = updateDto.StudentIds.First();
                    
                    // Validate student exists
                    var student = await uow.StudentRepository.GetByIdAsync(studentId);
                    if (student == null)
                    {
                        return Result<QrCode>.Failure($"Student with ID {studentId} not found");
                    }

                    // Create new assignment
                    var studentQrCode = new StudentQrCode
                    {
                        Id = Guid.NewGuid(),
                        QrCodeId = qrCode.Id,
                        StudentId = studentId
                    };

                    await uow.StudentQrCodeRepository.AddAsync(studentQrCode);
                }
            }

            await uow.QrCodeRepository.UpdateAsync(qrCode);
            await uow.CompleteAsync(ct);

            return Result<QrCode>.Success(qrCode);
        }
        catch (Exception ex)
        {
            return Result<QrCode>.Failure(ex.Message);
        }
    }

    public async Task<Result<bool>> DeleteQrCodeCrudAsync(Guid id, CancellationToken ct = default)
    {
        try
        {
            var qrCode = await uow.QrCodeRepository.GetByIdAsync(id);
            if (qrCode == null)
            {
                return Result<bool>.Failure("QR code not found");
            }

            await uow.QrCodeRepository.DeleteAsync(qrCode);
            await uow.CompleteAsync(ct);

            return Result<bool>.Success(true);
        }
        catch (Exception ex)
        {
            return Result<bool>.Failure(ex.Message);
        }
    }

    public async Task<Result<IEnumerable<StudentQrCode>>> LinkQrCodeToStudentsAsync(LinkQrCodeToStudentsDto linkDto, CancellationToken ct = default)
    {
        try
        {
            // Validate QR code exists
            var qrCode = await uow.QrCodeRepository.GetByIdAsync(linkDto.QrCodeId);
            if (qrCode == null)
            {
                return Result<IEnumerable<StudentQrCode>>.Failure("QR code not found");
            }

            if (linkDto.StudentIds == null || linkDto.StudentIds.Count == 0)
            {
                return Result<IEnumerable<StudentQrCode>>.Failure("Student IDs list cannot be empty");
            }

            // Check if QR code is already assigned to a student (enforce one student per QR code)
            var existingAssignment = await uow.StudentQrCodeRepository.GetByItemAsync(
                sqc => sqc.QrCodeId == linkDto.QrCodeId && sqc.DeletedAt == null);

            // Since one QR code can only be assigned to one student, we'll process the first student in the list
            var studentId = linkDto.StudentIds.First();

            // Validate student exists
            var student = await uow.StudentRepository.GetByIdAsync(studentId);
            if (student == null)
            {
                return Result<IEnumerable<StudentQrCode>>.Failure($"Student with ID {studentId} not found");
            }

            StudentQrCode studentQrCode;

            if (existingAssignment != null)
            {
                // If already assigned to this student, return existing assignment
                if (existingAssignment.StudentId == studentId)
                {
                    return Result<IEnumerable<StudentQrCode>>.Success(new[] { existingAssignment });
                }
                // If assigned to different student, update the assignment
                // Soft delete the existing assignment
                await uow.StudentQrCodeRepository.DeleteAsync(existingAssignment);
                
                // Create new assignment
                studentQrCode = new StudentQrCode
                {
                    Id = Guid.NewGuid(),
                    QrCodeId = linkDto.QrCodeId,
                    StudentId = studentId
                };
                await uow.StudentQrCodeRepository.AddAsync(studentQrCode);
            }
            else
            {
                // Create new assignment
                studentQrCode = new StudentQrCode
                {
                    Id = Guid.NewGuid(),
                    QrCodeId = linkDto.QrCodeId,
                    StudentId = studentId
                };
                await uow.StudentQrCodeRepository.AddAsync(studentQrCode);
            }

            await uow.CompleteAsync(ct);

            return Result<IEnumerable<StudentQrCode>>.Success(new[] { studentQrCode });
        }
        catch (Exception ex)
        {
            return Result<IEnumerable<StudentQrCode>>.Failure(ex.Message);
        }
    }
}
