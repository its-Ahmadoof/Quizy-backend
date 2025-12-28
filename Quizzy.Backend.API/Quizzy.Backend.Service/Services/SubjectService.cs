using FluentValidation;
using Quizzy.Backend.Core.Common;
using Quizzy.Backend.Core.Constant;
using Quizzy.Backend.Core.DTOs;
using Quizzy.Backend.Core.Entities;
using Quizzy.Backend.Core.Interfaces;
using Quizzy.Backend.Infrastructure.Specifications;
using Quizzy.Backend.Service.DTOs.Classes.Requests;
using Quizzy.Backend.Service.DTOs.Subjects.Requests;
using Quizzy.Backend.Service.IServices;
using Quizzy.Backend.Service.Validation.BaseValidation;

namespace Quizzy.Backend.Service.Services;

public class SubjectService(IUnitOfWork uow, IValidationService validator) : ISubjectService
{
    public async Task<Result<PagedResult<Subject>>> GetAllAsync(PaginationParameter paginationParameter, CancellationToken ct = default)
    {
        try
        {
            var spec = new BaseSpecification<Subject>()
                .Paginate(paginationParameter.Page, paginationParameter.PerPage)
                .UseCache(CacheKeys<Subject>.All);

            return Result<PagedResult<Subject>>.Success(await uow.SubjectRepository.PagedListAsync(spec, ct));
        }
        catch (Exception ex)
        {
            return Result<PagedResult<Subject>>.Failure(ex.Message);
        }
    }
    public async Task<Result<IEnumerable<Subject>>> GetAllAsync(CancellationToken ct = default)
    {
        try
        {
            var spec = new BaseSpecification<Subject>();
            var lessons = await uow.SubjectRepository.ListAsync(spec, ct);
            return Result<IEnumerable<Subject>>.Success(lessons);
        }
        catch (Exception ex)
        {
            return Result<IEnumerable<Subject>>.Failure(ex.Message);
        }
    }

    public async Task<Result<Subject>> GetByIdAsync(Guid Id, CancellationToken ct)
    {
        var spec = new BaseSpecification<Subject>(x => x.Id == Id);

        var subject = await uow.SubjectRepository.GetBySpecAsync(spec, ct);

        return subject is null
            ? Result<Subject>.Failure("Subject not found")
            : Result<Subject>.Success(subject);
    }
    public async Task<Guid> AddAsync(CreateSubjectDto createSubjectDto)
    {
        await validator.ValidateAsync(createSubjectDto);

        var classes = await uow.ClassRepository.GetAllAsync(x => createSubjectDto.ClassIds.Contains(x.Id));
        var subject = new Subject
        {
            Name = createSubjectDto.Name, 
            ClassSubjects = classes.Select(s => new ClassSubject
            {
                ClassId   = s.Id,
            }).ToList()
        };
        await uow.SubjectRepository.AddAsync(subject);
        await uow.CompleteAsync();
        return subject.Id;
    }

    public async Task<Guid> UpdateAsync(UpdateSubjectDto updateSubjectDto)
    {
        await validator.ValidateAsync(updateSubjectDto);
        var subject = await uow.SubjectRepository.GetByIdAsync(updateSubjectDto.Id);
        subject!.Name = updateSubjectDto.Name;

        var classes = await uow.ClassRepository.GetAllAsync(x => updateSubjectDto.ClassIds.Contains(x.Id));

        subject.ClassSubjects = classes.Select(s => new ClassSubject
        {
            SubjectId = subject.Id,
            ClassId =  s.Id
        }).ToList();
        await uow.SubjectRepository.UpdateAsync(subject);
        await uow.CompleteAsync();
        return subject.Id;
    }
    public async Task DeleteAsync(DeleteSubjectDto deleteSubjectDto)
    {
        await validator.ValidateAsync(deleteSubjectDto);
        var result = await uow.SubjectRepository.GetByIdWithAllIncludesAsync(deleteSubjectDto.Id);

        foreach (var ClassSubject in result!.ClassSubjects)
        {
            foreach (var TeacherClassSubject in ClassSubject.TeacherClassSubjects)
            {
                await uow.TeacherClassSubjectRepository.HardDeleteAsync(TeacherClassSubject);
            }
            await uow.ClassSubjectRepository.HardDeleteAsync(ClassSubject);
        }
        await uow.SubjectRepository.DeleteAsync(result);
        await uow.CompleteAsync();
    }
}