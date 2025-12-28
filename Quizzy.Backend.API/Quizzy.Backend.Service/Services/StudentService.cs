using FluentValidation;
using Quizzy.Backend.Core.Common;
using Quizzy.Backend.Core.Constant;
using Quizzy.Backend.Core.DTOs;
using Quizzy.Backend.Core.Entities;
using Quizzy.Backend.Core.Interfaces;
using Quizzy.Backend.Infrastructure.Specifications;
using Quizzy.Backend.Service.DTOs.Students.Requests;
using Quizzy.Backend.Service.DTOs.Subjects.Requests;
using Quizzy.Backend.Service.IServices;
using Quizzy.Backend.Service.Validation.BaseValidation;

namespace Quizzy.Backend.Service.Services;

public class StudentService(IUnitOfWork uow, IValidationService validator) : IStudentService
{
    public async Task<Result<PagedResult<Student>>> GetAllAsync(PaginationParameter paginationParameter, CancellationToken ct = default)
    {
        try
        {
            var spec = new BaseSpecification<Student>()
                .Paginate(paginationParameter.Page, paginationParameter.PerPage);

            return Result<PagedResult<Student>>.Success(await uow.StudentRepository.PagedListAsync(spec, ct));
        }
        catch (Exception ex)
        {

            return Result<PagedResult<Student>>.Failure(ex.Message);
        }
    }

    public async Task<Result<Student>> GetByIdAsync(Guid Id, CancellationToken ct)
    {
        //var spec = new BaseSpecification<Student>();
              //.UseCache(CacheKeys<Student>.ById(Id));

        var student = await uow.StudentRepository.GetByIdAsync(Id);
        return student is null
            ? Result<Student>.Failure("Student not found")
            : Result<Student>.Success(student);
    }
    public async Task<Guid> AddAsync(CreateStudentDto createStudentDto)
    {
        await validator.ValidateAsync(createStudentDto);
        var Student = new Student
        {
            FirstName = createStudentDto.FirstName,
            LastName = createStudentDto.LastName,
            Email = createStudentDto.Email,
            Password = createStudentDto.Password,
            PhoneNumber = createStudentDto.PhoneNumber
        };
        await uow.StudentRepository.AddAsync(Student);
        await uow.CompleteAsync();
        return Student.Id;
    }

    public async Task<Guid> UpdateAsync(UpdateStudentDto updateStudentDto)
    {
        await validator.ValidateAsync(updateStudentDto);
        var student = await uow.StudentRepository.GetByIdAsync(updateStudentDto.Id);
        student!.FirstName = updateStudentDto.FirstName;
        student!.LastName = updateStudentDto.LastName;
        student!.Email = updateStudentDto.Email;
        //student!.Password =updateStudentDto.Password;
        student!.PhoneNumber = updateStudentDto.PhoneNumber;


        await uow.StudentRepository.UpdateAsync(student);
        await uow.CompleteAsync();
        return student.Id;
    }
    public async Task DeleteAsync(DeleteStudentDto deleteStudentDto)
    {
        await validator.ValidateAsync(deleteStudentDto);
        var student = await uow.SubjectRepository.GetByIdAsync(deleteStudentDto.Id);
        await uow.SubjectRepository.DeleteAsync(student);
        await uow.CompleteAsync();
    }
}
