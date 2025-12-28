using FluentValidation;
using Quizzy.Backend.Core.Entities;
using Quizzy.Backend.Core.Interfaces;
using Quizzy.Backend.Service.Validation.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Quizzy.Backend.Service.Validation.Validators.Teachers
{
    public class DeleteTeacherValidator : EntityExistenceValidator<DeleteTeacherDto, Teacher>
    {
        public DeleteTeacherValidator(IUnitOfWork uow)
           : base(uow, u => u.TeacherRepository, dto => dto.Id)
        {

        }
    }
    public record DeleteTeacherDto(Guid Id);
}