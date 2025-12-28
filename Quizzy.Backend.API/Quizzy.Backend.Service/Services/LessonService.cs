using Quizzy.Backend.Core.Common;
using Quizzy.Backend.Core.Constant;
using Quizzy.Backend.Core.DTOs;
using Quizzy.Backend.Core.Entities;
using Quizzy.Backend.Core.Interfaces;
using Quizzy.Backend.Infrastructure.Specifications;
using Quizzy.Backend.Service.DTOs.Lessons.Request;
using Quizzy.Backend.Service.IServices;
using Quizzy.Backend.Service.Validation.BaseValidation;

namespace Quizzy.Backend.Service.Services;

public class LessonService(IUnitOfWork uow, IValidationService validator) : ILessonService
{
    public async Task<Result<PagedResult<Lesson>>> GetAllAsync(PaginationParameter paginationParameter, CancellationToken ct = default)
    {
        try
        {
            var spec = new BaseSpecification<Lesson>()
                .Include(x => x.Unit).Include(x => x.Unit.Subject)
                .Paginate(paginationParameter.Page, paginationParameter.PerPage);

            return Result<PagedResult<Lesson>>.Success(await uow.LessonRepository.PagedListAsync(spec, ct));
        }
        catch (Exception ex)
        {

            return Result<PagedResult<Lesson>>.Failure(ex.Message);
        }
    }
    public async Task<Result<IEnumerable<Lesson>>> GetAllAsync(CancellationToken ct = default)
    {
        try
        {
            var spec = new BaseSpecification<Lesson>()
                .Include(x => x.Unit).Include(x => x.Unit.Subject)
;
            var lessons = await uow.LessonRepository.ListAsync(spec, ct);
            return Result<IEnumerable<Lesson>>.Success(lessons);
        }
        catch (Exception ex)
        {
            return Result<IEnumerable<Lesson>>.Failure(ex.Message);
        }
    }

    public async Task<Result<Lesson>> GetByIdAsync(Guid Id, CancellationToken ct)
    {
        var spec = new BaseSpecification<Lesson>(x => x.Id == Id)
;

        var lesson = await uow.LessonRepository.GetBySpecAsync(spec, ct);

        return lesson is null
            ? Result<Lesson>.Failure("Lesson not found")
            : Result<Lesson>.Success(lesson);
    }
    public async Task<Guid> AddAsync(CreateLessonDto createLessonDto)
    {
        await validator.ValidateAsync(createLessonDto);
        var lesson = new Lesson
        {
            Name = createLessonDto.Name,
            Description = createLessonDto.Desc,
            UnitId = createLessonDto.UnitId
        };
        await uow.LessonRepository.AddAsync(lesson);
        await uow.CompleteAsync();
        return lesson.Id;
    }
    public async Task<IEnumerable<Guid>> AddRangeAsync(IEnumerable<CreateLessonDto> createLessonDtos)
    {
        var lessonIds = new List<Guid>();
        foreach (var createLessonDto in createLessonDtos)
        {
            await validator.ValidateAsync(createLessonDto);
            var lesson = new Lesson
            {
                Name = createLessonDto.Name,
                Description = createLessonDto.Desc,
                UnitId = createLessonDto.UnitId
            };
            await uow.LessonRepository.AddAsync(lesson);
            lessonIds.Add(lesson.Id);
        }
        await uow.CompleteAsync();
        return lessonIds;
    }
    public async Task<Guid> UpdateAsync(UpdateLessonDto updateLessonDto)
    {
        await validator.ValidateAsync(updateLessonDto);
        var lesson = await uow.LessonRepository.GetByIdAsync(updateLessonDto.Id);
        lesson!.Name = updateLessonDto.Name;
        lesson.Description = updateLessonDto.Desc;
        lesson.UnitId = updateLessonDto.UnitId;

        await uow.LessonRepository.UpdateAsync(lesson);
        await uow.CompleteAsync();
        return lesson.Id;
    }
    public async Task DeleteAsync(DeleteLessonDto deleteLessonDto)
    {
        await validator.ValidateAsync(deleteLessonDto.Id);
        var lesson = await uow.LessonRepository.GetByIdAsync(deleteLessonDto.Id);
        await uow.LessonRepository.DeleteAsync(lesson);
        await uow.CompleteAsync();
    }

}
