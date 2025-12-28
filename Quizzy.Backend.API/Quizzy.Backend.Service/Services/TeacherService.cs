using Quizzy.Backend.Core.Common;
using Quizzy.Backend.Core.Constant;
using Quizzy.Backend.Core.DTOs;
using Quizzy.Backend.Core.Entities;
using Quizzy.Backend.Core.Interfaces;
using Quizzy.Backend.Infrastructure.Specifications;
using Quizzy.Backend.Service.DTOs.Teachers.Requests;
using Quizzy.Backend.Service.IServices;
using Quizzy.Backend.Service.Validation.BaseValidation;
using Quizzy.Backend.Service.Validation.Validators.Teachers;

namespace Quizzy.Backend.Service.Services;

public class TeacherService(IUnitOfWork uow, IValidationService validator) : ITeacherService
{

    public async Task<Result<IEnumerable<Teacher>>> GetAllAsync(CancellationToken ct = default)
    {
        try
        {
            var spec = new BaseSpecification<Teacher>();
            var lessons = await uow.TeacherRepository.ListAsync(spec, ct);
            return Result<IEnumerable<Teacher>>.Success(lessons);
        }
        catch (Exception ex)
        {
            return Result<IEnumerable<Teacher>>.Failure(ex.Message);
        }
    }
    public async Task<Result<PagedResult<Teacher>>> GetAllAsync(PaginationParameter paginationParameter,
        CancellationToken ct = default)
    {
        try
        {
            var spec = new BaseSpecification<Teacher>()
            .Paginate(paginationParameter.Page, paginationParameter.PerPage);

            return Result<PagedResult<Teacher>>.Success(await uow.TeacherRepository.PagedListAsync(spec, ct));
        }
        catch (Exception ex)
        {

            return Result<PagedResult<Teacher>>.Failure(ex.Message);
        }
    }

    public async Task<Result<Teacher>> GetByIdAsync(Guid teacherId, CancellationToken ct = default)
    {
        var spec = new BaseSpecification<Teacher>(x => x.Id == teacherId);

        var teacher = await uow.TeacherRepository.GetBySpecAsync(spec, ct);

        return teacher is null
            ? Result<Teacher>.Failure("Teacher not found")
            : Result<Teacher>.Success(teacher);
    }

    public async Task<Guid> AddAsync(CreateTeacherDto createTeacherDto)
    {
        await validator.ValidateAsync(createTeacherDto);

        var teacherSubjects = new List<TeacherClassSubject>();

        var teacher = new Teacher
        {
            Id = Guid.NewGuid(),
            FirstName = createTeacherDto.FirstName,
            LastName = createTeacherDto.LastName,
            PhoneNumber = createTeacherDto.PhoneNumber,
            Description = createTeacherDto.Description,
            CreatedAt = DateTime.UtcNow,
            Url = createTeacherDto.Url,
        };

        if (createTeacherDto.ClassSubjects.Count > 0)
        {
            var teacherClassSubjects = new List<TeacherClassSubject>();

            foreach (var classSubject in createTeacherDto.ClassSubjects)
            {
                var dbClassSubject = await uow.ClassSubjectRepository.GetByItemAsync(x => x.ClassId == classSubject.ClassId && x.SubjectId == classSubject.SubjectId);

                if (dbClassSubject != null)
                {
                    teacherClassSubjects.Add(new TeacherClassSubject()
                    {
                        ClassSubjectId = dbClassSubject.Id,
                        TeacherId = teacher.Id
                    });
                }
            }
            teacher.TeacherSubjects.AddRange(teacherClassSubjects);
        }

        await uow.TeacherRepository.AddAsync(teacher);
        await uow.CompleteAsync();

        return teacher.Id;
    }

    public async Task<Guid> UpdateAsync(UpdateTeacherDto updateTeacherDto)
    {
        await validator.ValidateAsync(updateTeacherDto);
        var teacher = await uow.TeacherRepository.GetByIdAsync(updateTeacherDto.Id);

        teacher!.FirstName = updateTeacherDto.FirstName;
        teacher!.LastName = updateTeacherDto.LastName;
        teacher!.PhoneNumber = updateTeacherDto.Phone;
        teacher!.Description = updateTeacherDto.Desc;
        teacher!.Url = updateTeacherDto.Url;

        await uow.TeacherRepository.UpdateAsync(teacher);
        await uow.CompleteAsync();

        return teacher.Id;
    }
    public async Task DeleteAsync(Guid id)
    {
        await validator.ValidateAsync(new DeleteTeacherDto(id));

        var teacher = await uow.TeacherRepository
            .GetByIdWithAllIncludesAsync(id);

        if (teacher == null)
            throw new Exception("Teacher not found.");

        // Delete related TeacherClassSubject links
        var teacherSubjects = teacher.TeacherSubjects.ToList();
        foreach (var ts in teacherSubjects)
        {
            await uow.TeacherClassSubjectRepository.DeleteAsync(ts);
        }

        // Delete related Quizzes
        var quizzes = await uow.QuizRepository.GetAllAsync(q => q.TeacherId == teacher.Id);
        foreach (var quiz in quizzes)
        {
            // Delete LinkedQuizzes if any
            var linked = await uow.LinkedQuizRepository.GetAllAsync(lq => lq.QuizId == quiz.Id);
            foreach (var lq in linked)
            {
                await uow.LinkedQuizRepository.DeleteAsync(lq);
            }

            await uow.QuizRepository.DeleteAsync(quiz);
        }

        // Finally delete the teacher
        await uow.TeacherRepository.DeleteAsync(teacher);

        await uow.CompleteAsync();
    }

}