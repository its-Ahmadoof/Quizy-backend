using Quizzy.Backend.Core.Common;
using Quizzy.Backend.Core.Constant;
using Quizzy.Backend.Core.DTOs;
using Quizzy.Backend.Core.Entities;
using Quizzy.Backend.Core.Interfaces;
using Quizzy.Backend.Infrastructure.Specifications;
using Quizzy.Backend.Service.DTOs.Classes.Requests;
using Quizzy.Backend.Service.IServices;
using Quizzy.Backend.Service.Validation.BaseValidation;
using Quizzy.Backend.Service.Validation.Validators.Classes;
using System.ComponentModel.DataAnnotations;

namespace Quizzy.Backend.Service.Services
{
    public class ClassService(IUnitOfWork uow, IValidationService validator) : IClassService
    {
        public async Task<Result<PagedResult<Class>>> GetAllAsync(PaginationParameter paginationParameter,
            CancellationToken ct = default)
        {
            try
            {
                var spec = new BaseSpecification<Class>()
                    .Include(x => x.ClassSubjects)
                    .ThenInclude(x => x.ClassSubjects, x => x.Subject)
                    .Paginate(paginationParameter.Page, paginationParameter.PerPage);

                return Result<PagedResult<Class>>.Success(await uow.ClassRepository.PagedListAsync(spec, ct));
            }
            catch (Exception ex)
            {

                return Result<PagedResult<Class>>.Failure(ex.Message);
            }
        }
        public async Task<Result<IEnumerable<Class>>> GetAllAsync(CancellationToken ct = default)
        {
            try
            {
                var spec = new BaseSpecification<Class>()
                     .Include(x => x.ClassSubjects)
                    .ThenInclude(x => x.ClassSubjects, x => x.Subject);
                var lessons = await uow.ClassRepository.ListAsync(spec, ct);
                return Result<IEnumerable<Class>>.Success(lessons);
            }
            catch (Exception ex)
            {
                return Result<IEnumerable<Class>>.Failure(ex.Message);
            }
        }
        public async Task<Result<Class>> GetByIdAsync(Guid id, CancellationToken ct = default)
        {
            var spec = new BaseSpecification<Class>(x => x.Id == id)
                .Include(x => x.ClassSubjects)
                .ThenInclude(x => x.ClassSubjects, x => x.Subject);


            var dbClass = await uow.ClassRepository.GetBySpecAsync(spec, ct);

            return dbClass is null
                ? Result<Class>.Failure("Teacher not found")
                : Result<Class>.Success(dbClass);
        }

        public async Task<Guid> AddAsync(CreateClassDto createClassDto)
        {
            await validator.ValidateAsync(createClassDto);

           // var subjects = await uow.SubjectRepository.GetAllAsync(x => createClassDto.SubjectIds.Contains(x.Id));
            var Class = new Class
            {
                Name = createClassDto.Name,
                //ClassSubjects = subjects.Select(s => new ClassSubject
                //{
                //    SubjectId = s.Id
                //}).ToList()
            };

            await uow.ClassRepository.AddAsync(Class);
            await uow.CompleteAsync();
            return Class.Id;
        }

        public async Task<Guid> UpdateAsync(UpdateClassDto updateClassDto)
        {
            await validator.ValidateAsync(updateClassDto);

            var result = await uow.ClassRepository.GetByIdAsync(updateClassDto.Id, includes: x => x.ClassSubjects);
            result!.Name = updateClassDto.Name;
            result.ClassSubjects.Clear();

            //var subjects = await uow.SubjectRepository.GetAllAsync(x => updateClassDto.SubjectIds.Contains(x.Id));
            //result.ClassSubjects = subjects.Select(s => new ClassSubject
            //{
            //    SubjectId = s.Id,
            //    ClassId = result.Id
            //}).ToList();

            await uow.ClassRepository.UpdateAsync(result);
            await uow.CompleteAsync();
            return result.Id;
        }

        public async Task DeleteAsync(DeleteClassDto deleteClassDto)
        {
            await validator.ValidateAsync(deleteClassDto);
            var classEntity = await uow.ClassRepository.GetClassWithIncludes(deleteClassDto.Id);

            var classSubjects = classEntity!.ClassSubjects.ToList();

            foreach (var cs in classSubjects)
            {
                // Load TeacherClassSubjects for each ClassSubject
                var teacherLinks = await uow.TeacherClassSubjectRepository
                    .GetAllAsync(x => x.ClassSubjectId == cs.Id);

                // Delete TeacherClassSubject links
                foreach (var link in teacherLinks)
                {
                    await uow.TeacherClassSubjectRepository.DeleteAsync(link);
                }

                // Delete ClassSubject
                await uow.ClassSubjectRepository.DeleteAsync(cs);
            }
            // Finally, delete the class itself
            await uow.ClassRepository.DeleteAsync(classEntity);
            await uow.CompleteAsync();
        }
    }
}