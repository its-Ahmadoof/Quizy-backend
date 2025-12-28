using Quizzy.Backend.Core.Common;
using Quizzy.Backend.Core.Constant;
using Quizzy.Backend.Core.DTOs;
using Quizzy.Backend.Core.Entities;
using Quizzy.Backend.Core.Interfaces;
using Quizzy.Backend.Infrastructure.Specifications;
using Quizzy.Backend.Service.DTOs.Questions.Requests;
using Quizzy.Backend.Service.IServices;

namespace Quizzy.Backend.Service.Services;

public class QuestionService(IUnitOfWork unitOfWork) : IQuestionService
{
    public async Task<Guid> AddAsync(CreateQuestionDto createQuestionDto)
    {
        List<Answer> answers = new List<Answer>();

        foreach (var answer in createQuestionDto.Answers)
        {
            answers.Add(new Answer()
            {
                Title = answer.Title,
                IsCorrect = answer.IsCorrect
            });
        }

        var newQuestion = new Question()
        {
            Id = Guid.NewGuid(),
            Title = createQuestionDto.Title,
            Description = createQuestionDto.Description,
            Hint = createQuestionDto.Hint,
            Answers = answers,
        };

        newQuestion.QuestionLessons = createQuestionDto.LessonIds.Select(x => new QuestionLesson()
        {
            LessonId = x,
            QuestionId = newQuestion.Id,

        }).ToList();

        await unitOfWork.QuestionRepository.AddAsync(newQuestion);
        await unitOfWork.CompleteAsync();

        return newQuestion.Id;
    }

    public async Task DeleteAsync(Guid id)
    {
        var question = await unitOfWork.QuestionRepository.GetByIdAsync(id);
        if (question == null)
        {
            throw new KeyNotFoundException($"Question with ID {id} not found");
        }
        await unitOfWork.QuestionRepository.DeleteAsync(question);
        await unitOfWork.CompleteAsync();
    }

    public async Task<Result<PagedResult<Question>>> GetAllAsync(PaginationParameter paginationParameter, CancellationToken ct = default)
    {
        try
        {
            var spec = new BaseSpecification<Question>()
                .Include(x => x.Answers)
                .ThenInclude(x => x.QuestionLessons, x => x.Lesson)
                .Paginate(paginationParameter.Page, paginationParameter.PerPage);

            return Result<PagedResult<Question>>.Success(await unitOfWork.QuestionRepository.PagedListAsync(spec, ct));
        }
        catch (Exception ex)
        {

            return Result<PagedResult<Question>>.Failure(ex.Message);
        }
    }

    public async Task<Result<IEnumerable<Question>>> GetAllAsync(CancellationToken ct = default)
    {
        try
        {
            var spec = new BaseSpecification<Question>()
                .Include(x => x.Answers)
                .ThenInclude(x => x.QuestionLessons, x => x.Lesson);

            var questions = await unitOfWork.QuestionRepository.ListAsync(spec, ct);
            return Result<IEnumerable<Question>>.Success(questions);
        }
        catch (Exception ex)
        {
            return Result<IEnumerable<Question>>.Failure(ex.Message);
        }
    }

    public async Task<Result<Question>> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        var spec = new BaseSpecification<Question>(x => x.Id == id)
              .Include(x => x.Answers)
                .ThenInclude(x => x.QuestionLessons, x => x.Lesson);


        var dbQestion = await unitOfWork.QuestionRepository.GetBySpecAsync(spec, ct);

        return dbQestion is null
            ? Result<Question>.Failure("Teacher not found")
            : Result<Question>.Success(dbQestion);
    }

    public async Task<Guid> UpdateAsync(CreateQuestionDto updateQestionDto)
    {
        var existingQuestion = await unitOfWork.QuestionRepository.GetByIdAsync(updateQestionDto.Id!.Value, x => x.QuestionLessons, y => y.Answers);
        if (existingQuestion == null)
        {
            throw new KeyNotFoundException($"Question with ID {updateQestionDto.Id} not found");
        }
        existingQuestion.Title = updateQestionDto.Title;
        existingQuestion.Description = updateQestionDto.Description;
        existingQuestion.Hint = updateQestionDto.Hint;

        // Update QuestionLessons
        existingQuestion.QuestionLessons.Clear();
        foreach (var lessonId in updateQestionDto.LessonIds)
        {
            existingQuestion.QuestionLessons.Add(new QuestionLesson
            {
                LessonId = lessonId,
                QuestionId = existingQuestion.Id,

            });
        }

        // Update Answers
        existingQuestion.Answers.Clear();
        foreach (var answerDto in updateQestionDto.Answers)
        {
            existingQuestion.Answers.Add(new Answer
            {
                Title = answerDto.Title,
                QuistionId = existingQuestion.Id,
                IsCorrect = answerDto.IsCorrect,

            });
        }
        return existingQuestion.Id;
    }
}
