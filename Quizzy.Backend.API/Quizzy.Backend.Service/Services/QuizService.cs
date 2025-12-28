using System;
using System.Linq;
using Quizzy.Backend.Core.Common;
using Quizzy.Backend.Core.Constant;
using Quizzy.Backend.Core.DTOs;
using Quizzy.Backend.Core.Entities;
using Quizzy.Backend.Core.Interfaces;
using Quizzy.Backend.Infrastructure.Specifications;
using Quizzy.Backend.Service.DTOs.Quizes.Requests;
using Quizzy.Backend.Service.DTOs.Quizes.Responses;
using Quizzy.Backend.Service.IServices;

namespace Quizzy.Backend.Service.Services;

public class QuizService(IUnitOfWork uow) : IQuizService
{
    public async Task<Result<PagedResult<Quiz>>> GetAll(PaginationParameter paginationParameter, QuizFilterDto? filter, Guid? studentId, CancellationToken cancellationToken)
    {
        try
        {
            var spec = new BaseSpecification<Quiz>()
                .Include(x => x.LinkedQuizes)
                .Include(x => x.Teacher)
                .Include(x => x.QuizQuestions)
                .ApplyNoTracking();

            var hasFilter = false;
            HashSet<Guid>? purchasedSubjectIds = null;

            if (filter?.TeacherId is Guid teacherId)
            {
                hasFilter = true;
                spec.Where(x => x.TeacherId == teacherId);
            }

            if (filter?.SubjectId is Guid subjectId)
            {
                hasFilter = true;
                spec.Where(x => x.LinkedQuizes.Any(lq => lq.QuizBelong == QuizBelong.Subject && lq.EntityId == subjectId));
            }

            if (filter?.IsLesson is bool isLesson)
            {
                hasFilter = true;
                if (isLesson)
                {
                    spec.Where(x => x.LinkedQuizes.Any(lq => lq.QuizBelong == QuizBelong.Lesson));
                }
                else
                {
                    spec.Where(x => !x.LinkedQuizes.Any(lq => lq.QuizBelong == QuizBelong.Lesson));
                }
            }

            if (filter?.IsSolved is bool isSolved)
            {
                if (studentId is null)
                {
                    return Result<PagedResult<Quiz>>.Failure("StudentId is required when filtering by solved status.");
                }

                hasFilter = true;
                var studentGuid = studentId.Value;

                if (isSolved)
                {
                    spec.Where(q =>
                        q.QuizQuestions.Count > 0 &&
                        q.StudentQuizQuestions.Count(sqq => sqq.StudentId == studentGuid) >= q.QuizQuestions.Count);
                }
                else
                {
                    spec.Where(q =>
                        q.QuizQuestions.Count == 0 ||
                        q.StudentQuizQuestions.Count(sqq => sqq.StudentId == studentGuid) < q.QuizQuestions.Count);
                }
            }

            if (filter?.IsBought is bool isBought)
            {
                if (studentId is null)
                {
                    return Result<PagedResult<Quiz>>.Failure("StudentId is required when filtering by purchase status.");
                }

                hasFilter = true;
                purchasedSubjectIds ??= await GetPurchasedSubjectIdsAsync(studentId.Value, cancellationToken);

                if (isBought && purchasedSubjectIds.Count == 0)
                {
                    var emptyResult = new PagedResult<Quiz>(new List<Quiz>(), 0, paginationParameter.Page, paginationParameter.PerPage);
                    return Result<PagedResult<Quiz>>.Success(emptyResult);
                }

                if (isBought)
                {
                    spec.Where(q =>
                        q.LinkedQuizes.Any(lq => lq.QuizBelong == QuizBelong.Subject && purchasedSubjectIds.Contains(lq.EntityId)));
                }
                else
                {
                    spec.Where(q =>
                        !q.LinkedQuizes.Any(lq => lq.QuizBelong == QuizBelong.Subject && purchasedSubjectIds.Contains(lq.EntityId)));
                }
            }
            else if (studentId is Guid studentGuid)
            {
                purchasedSubjectIds = await GetPurchasedSubjectIdsAsync(studentGuid, cancellationToken);
            }

            spec.Paginate(paginationParameter.Page, paginationParameter.PerPage);


            var pagedQuizes = await uow.QuizRepository.PagedListAsync(spec, cancellationToken);

            await PopulateLinkedQuizNamesAsync(pagedQuizes.Items, cancellationToken);
            await ApplyStudentProgressAsync(pagedQuizes.Items, studentId, cancellationToken);
            ApplyStudentPurchase(pagedQuizes.Items, purchasedSubjectIds);
            StripCircularReferences(pagedQuizes.Items);

            return Result<PagedResult<Quiz>>.Success(pagedQuizes);
        }
        catch (Exception ex)
        {

            return Result<PagedResult<Quiz>>.Failure(ex.Message);
        }
    }
    public async Task<Result<Dictionary<Guid, int>>> GetQuizCountsByTeacherIdsAsync(IEnumerable<Guid> teacherIds, CancellationToken cancellationToken = default)
    {
        try
        {
            var ids = teacherIds?
                .Where(id => id != Guid.Empty)
                .Distinct()
                .ToList() ?? new List<Guid>();

            if (ids.Count == 0)
            {
                return Result<Dictionary<Guid, int>>.Success(new Dictionary<Guid, int>());
            }

            var spec = new BaseSpecification<Quiz>(q => ids.Contains(q.TeacherId))
                .Select(q => q.TeacherId)
                .ApplyNoTracking();

            var teacherIdList = await uow.QuizRepository.GetProjectedAsync<Guid>(spec);

            var counts = teacherIdList
                .GroupBy(id => id)
                .ToDictionary(group => group.Key, group => group.Count());

            return Result<Dictionary<Guid, int>>.Success(counts);
        }
        catch (Exception ex)
        {
            return Result<Dictionary<Guid, int>>.Failure(ex.Message);
        }
    }
    public async Task<Result<IEnumerable<Quiz>>> GetAllAsync(Guid? studentId = null, CancellationToken ct = default)
    {
        try
        {
            var spec = new BaseSpecification<Quiz>()
                .Include(x => x.LinkedQuizes)
                .Include(x => x.Teacher)
                .Include(x => x.QuizQuestions)
                .ApplyNoTracking()
                .UseCache(CacheKeys<Quiz>.All);
            var quizzes = await uow.QuizRepository.ListAsync(spec, ct);

            await PopulateLinkedQuizNamesAsync(quizzes, ct);
            await ApplyStudentProgressAsync(quizzes, studentId, ct);
            HashSet<Guid>? purchasedSubjectIds = null;
            if (studentId is Guid studentGuid)
            {
                purchasedSubjectIds = await GetPurchasedSubjectIdsAsync(studentGuid, ct);
            }
            ApplyStudentPurchase(quizzes, purchasedSubjectIds);
            StripCircularReferences(quizzes);

            return Result<IEnumerable<Quiz>>.Success(quizzes);
        }
        catch (Exception ex)
        {
            return Result<IEnumerable<Quiz>>.Failure(ex.Message);
        }
    }

    public async Task<Result<Quiz>> Get(Guid id, Guid? studentId, CancellationToken cancellationToken)
    {

        var spec = new BaseSpecification<Quiz>(x => x.Id == id)
            .Include(x => x.Teacher)
            .Include(x => x.LinkedQuizes)
            .Include(x => x.QuizQuestions)
            .ThenInclude(x => x.QuizQuestions, x => x.Question)
            .Include("QuizQuestions.Question.Answers")
            .Include("QuizQuestions.Question.QuestionLessons.Lesson")
            .ApplyNoTracking();
           // .UseCache(CacheKeys<Quiz>.ById(id));

        var quiz = await uow.QuizRepository.GetBySpecAsync(spec, cancellationToken);

        if (quiz is null)
        {
            return Result<Quiz>.Failure("Teacher not found");
        }

        await PopulateLinkedQuizNamesAsync(new[] { quiz }, cancellationToken);
        await ApplyStudentProgressAsync(new[] { quiz }, studentId, cancellationToken);
        if (studentId is Guid studentGuid)
        {
            var purchasedSubjectIds = await GetPurchasedSubjectIdsAsync(studentGuid, cancellationToken);
            ApplyStudentPurchase(new[] { quiz }, purchasedSubjectIds);
        }
        StripCircularReferences(new[] { quiz });

        return Result<Quiz>.Success(quiz);
    }
    public async Task<Result<Quiz>> GetQuizByTeacherId(Guid teacherId, CancellationToken cancellationToken)
    {
        var spec = new BaseSpecification<Quiz>(x => x.TeacherId == teacherId)
        .Include(x => x.LinkedQuizes)
        .Include(x => x.QuizQuestions)
        .ThenInclude(x => x.QuizQuestions, x => x.Question)
        .Include("QuizQuestions.Question.Answers")
        .Include("QuizQuestions.Question.QuestionLessons.Lesson")
        .UseCache(CacheKeys<Quiz>.ById(teacherId));

        var quiz = await uow.QuizRepository.GetBySpecAsync(spec, cancellationToken);

        await PopulateLinkedQuizNamesAsync(quiz is null ? Array.Empty<Quiz>() : new[] { quiz }, cancellationToken);
        return quiz is null
            ? Result<Quiz>.Failure("Quiz not found")
            : Result<Quiz>.Success(quiz);

    }
    public async Task<Result<Quiz>> GetQuizBySbjectId(Guid subjectId, CancellationToken cancellationToken)
    {
        var spec = new BaseSpecification<Quiz>(x => x.LinkedQuizes.Any(x=>x.QuizBelong==QuizBelong.Subject && x.EntityId==subjectId))
             .Include(x => x.LinkedQuizes)
             .Include(x => x.QuizQuestions)
             .ThenInclude(x => x.QuizQuestions, x => x.Question)
             .Include("QuizQuestions.Question.Answers")
             .Include("QuizQuestions.Question.QuestionLessons.Lesson")
             .UseCache(CacheKeys<Quiz>.ById(subjectId));

        var quiz = await uow.QuizRepository.GetBySpecAsync(spec, cancellationToken);

        await PopulateLinkedQuizNamesAsync(quiz is null ? Array.Empty<Quiz>() : new[] { quiz }, cancellationToken);
        return quiz is null
            ? Result<Quiz>.Failure("Quiz not found")
            : Result<Quiz>.Success(quiz);

    }

    public async Task<Result<IEnumerable<Quiz>>> GetQuizzesByTeacherIdAsync(Guid teacherId, Guid? studentId = null, CancellationToken cancellationToken = default)
    {
        try
        {
            var spec = new BaseSpecification<Quiz>(x => x.TeacherId == teacherId)
                .Include(x => x.LinkedQuizes)
                .Include(x => x.Teacher)
                .Include(x => x.QuizQuestions)
                .ApplyNoTracking();

            var quizzes = await uow.QuizRepository.ListAsync(spec, cancellationToken);

            await PopulateLinkedQuizNamesAsync(quizzes, cancellationToken);
            await ApplyStudentProgressAsync(quizzes, studentId, cancellationToken);
            StripCircularReferences(quizzes);

            return Result<IEnumerable<Quiz>>.Success(quizzes);
        }
        catch (Exception ex)
        {
            return Result<IEnumerable<Quiz>>.Failure(ex.Message);
        }
    }

    public async Task<Result<IEnumerable<Quiz>>> GetQuizzesBySubjectIdAsync(Guid subjectId, Guid? studentId = null, CancellationToken cancellationToken = default)
    {
        try
        {
            var spec = new BaseSpecification<Quiz>(x => x.LinkedQuizes.Any(lq => lq.QuizBelong == QuizBelong.Subject && lq.EntityId == subjectId))
                .Include(x => x.LinkedQuizes)
                .Include(x => x.Teacher)
                .Include(x => x.QuizQuestions)
                .ApplyNoTracking();

            var quizzes = await uow.QuizRepository.ListAsync(spec, cancellationToken);

            await PopulateLinkedQuizNamesAsync(quizzes, cancellationToken);
            await ApplyStudentProgressAsync(quizzes, studentId, cancellationToken);
            StripCircularReferences(quizzes);

            return Result<IEnumerable<Quiz>>.Success(quizzes);
        }
        catch (Exception ex)
        {
            return Result<IEnumerable<Quiz>>.Failure(ex.Message);
        }
    }

    public async Task<Result<QuizSubmissionResult>> SubmitQuizResultAsync(SubmitQuizResultDto dto, CancellationToken cancellationToken = default)
    {
        try
        {
            if (dto.QuizId == Guid.Empty)
            {
                return Result<QuizSubmissionResult>.Failure("QuizId is required.");
            }

            if (dto.StudentId == Guid.Empty)
            {
                return Result<QuizSubmissionResult>.Failure("StudentId is required.");
            }

            var questionResults = dto.Questions?.ToList() ?? new List<SubmittedQuestionResultDto>();
            if (questionResults.Count == 0)
            {
                return Result<QuizSubmissionResult>.Failure("At least one question result is required.");
            }

            if (questionResults.Any(q => q.QuestionId == Guid.Empty))
            {
                return Result<QuizSubmissionResult>.Failure("QuestionId is required for each result.");
            }

            if (questionResults.Any(q => q.AnswerId == Guid.Empty))
            {
                return Result<QuizSubmissionResult>.Failure("AnswerId is required for each result.");
            }

            var duplicateQuestionIds = questionResults
                .GroupBy(q => q.QuestionId)
                .Where(g => g.Count() > 1)
                .Select(g => g.Key)
                .ToList();

            if (duplicateQuestionIds.Count > 0)
            {
                return Result<QuizSubmissionResult>.Failure("Duplicate question results are not allowed.");
            }

            var quizSpec = new BaseSpecification<Quiz>(q => q.Id == dto.QuizId)
                .Include(q => q.QuizQuestions)
                .ThenInclude(x => x.QuizQuestions, x => x.Question)
                .Include("QuizQuestions.Question.Answers")
                .ApplyNoTracking();

            var quiz = await uow.QuizRepository.GetBySpecAsync(quizSpec, cancellationToken);
            if (quiz is null)
            {
                return Result<QuizSubmissionResult>.Failure("Quiz not found.");
            }

            var student = await uow.StudentRepository.GetByIdAsync(dto.StudentId);
            if (student is null)
            {
                return Result<QuizSubmissionResult>.Failure("Student not found.");
            }

            var quizQuestions = quiz.QuizQuestions?.ToList() ?? new List<QuizQuestion>();
            var quizQuestionIds = quizQuestions.Select(q => q.QuestionId).ToHashSet();
            var invalidQuestions = questionResults
                .Where(qr => !quizQuestionIds.Contains(qr.QuestionId))
                .Select(qr => qr.QuestionId)
                .ToList();

            if (invalidQuestions.Count > 0)
            {
                return Result<QuizSubmissionResult>.Failure("One or more questions do not belong to the quiz.");
            }

            var answersByQuestionId = quizQuestions
                .Where(q => q.Question?.Answers is not null)
                .ToDictionary(
                    q => q.QuestionId,
                    q => q.Question!.Answers!
                        .Where(a => a is not null)
                        .ToDictionary(a => a.Id, a => a.IsCorrect));

            var invalidAnswerIds = questionResults
                .Where(qr => !answersByQuestionId.TryGetValue(qr.QuestionId, out var answers) || !answers.ContainsKey(qr.AnswerId))
                .Select(qr => qr.AnswerId)
                .ToList();

            if (invalidAnswerIds.Count > 0)
            {
                return Result<QuizSubmissionResult>.Failure("One or more answers do not belong to the specified question.");
            }

            var existingSpec = new BaseSpecification<StudentQuizQuestion>(sqq =>
                sqq.StudentId == dto.StudentId && sqq.QuizId == dto.QuizId);

            var existingEntries = await uow.StudentQuizQuestion.ListAsync(existingSpec, cancellationToken);
            if (existingEntries.Count > 0)
            {
                await uow.StudentQuizQuestion.DeleteRangeAsync(existingEntries);
            }

            foreach (var questionResult in questionResults)
            {
                var entry = new StudentQuizQuestion
                {
                    Id = Guid.NewGuid(),
                    StudentId = dto.StudentId,
                    QuizId = dto.QuizId,
                    QuestionId = questionResult.QuestionId,
                    AnswerId = questionResult.AnswerId,
                    TimeSpentSeconds = Math.Max(0, questionResult.TimeSpentSeconds),
                    CreatedAt = DateTime.UtcNow
                };

                await uow.StudentQuizQuestion.AddAsync(entry);
            }

            await uow.CompleteAsync(cancellationToken);

            var solvedCount = questionResults.Count;
            var totalQuestions = quizQuestions.Count;
            var timeSpent = questionResults.Sum(qr => Math.Max(0, qr.TimeSpentSeconds));
            var solvedPercentage = totalQuestions == 0
                ? 0
                : Math.Round((double)solvedCount / totalQuestions * 100, 2);
            var isCompleted = totalQuestions > 0 && solvedCount >= totalQuestions;

            var submission = new QuizSubmissionResult(
                dto.QuizId,
                dto.StudentId,
                totalQuestions,
                solvedCount,
                solvedPercentage,
                isCompleted,
                timeSpent);

            return Result<QuizSubmissionResult>.Success(submission);
        }
        catch (Exception ex)
        {
            return Result<QuizSubmissionResult>.Failure(ex.Message);
        }
    }

    public async Task<Result<StudentQuizAnswersResult>> GetStudentQuizAnswersAsync(Guid quizId, Guid studentId, CancellationToken cancellationToken = default)
    {
        try
        {
            if (quizId == Guid.Empty)
            {
                return Result<StudentQuizAnswersResult>.Failure("QuizId is required.");
            }

            if (studentId == Guid.Empty)
            {
                return Result<StudentQuizAnswersResult>.Failure("StudentId is required.");
            }

            var quizSpec = new BaseSpecification<Quiz>(q => q.Id == quizId)
                .Include(q => q.Teacher)
                .Include(q => q.LinkedQuizes)
                .Include(q => q.QuizQuestions)
                .ThenInclude(x => x.QuizQuestions, x => x.Question)
                .Include("QuizQuestions.Question.Answers")
                .Include("QuizQuestions.Question.QuestionLessons.Lesson")
                .ApplyNoTracking();

            var quiz = await uow.QuizRepository.GetBySpecAsync(quizSpec, cancellationToken);
            if (quiz is null)
            {
                return Result<StudentQuizAnswersResult>.Failure("Quiz not found.");
            }

            var answersSpec = new BaseSpecification<StudentQuizQuestion>(sqq =>
                    sqq.StudentId == studentId && sqq.QuizId == quizId)
                .Include(sqq => sqq.Answer)
                .ApplyNoTracking();

            var entries = await uow.StudentQuizQuestion.ListAsync(answersSpec, cancellationToken);

            await ApplyStudentProgressAsync(new[] { quiz }, studentId, cancellationToken);
            StripCircularReferences(new[] { quiz });

            var answers = entries
                .Select(e => new StudentQuestionAnswerResult(
                    e.QuestionId,
                    e.AnswerId ?? Guid.Empty,
                    e.TimeSpentSeconds,
                    e.Answer?.IsCorrect ?? false))
                .ToList();

            var result = new StudentQuizAnswersResult(quiz, studentId, answers);
            return Result<StudentQuizAnswersResult>.Success(result);
        }
        catch (Exception ex)
        {
            return Result<StudentQuizAnswersResult>.Failure(ex.Message);
        }
    }

    public async Task<Guid> AddAsync(CreateQuizDto createQuizDto)
    {
        var quizQuestions = new List<QuizQuestion>();
        foreach (var question in createQuizDto.QuestionDtos)
        {
            Question questionEntity;
            if (!question.Id.HasValue)
            {
                var answers = question.Answers.Select(answer => new Answer
                {
                    Title = answer.Title,
                    IsCorrect = answer.IsCorrect
                }).ToList();

                questionEntity = new Question
                {
                    Id = Guid.NewGuid(),
                    Title = question.Title,
                    Description = question.Description,
                    Hint = question.Hint,
                    Answers = answers,
                };

                questionEntity.QuestionLessons = question.LessonIds.Select(x => new QuestionLesson
                {
                    LessonId = x,
                    QuestionId = questionEntity.Id,
                }).ToList();
            }
            else
            {
                questionEntity = await uow.QuestionRepository.GetByIdAsync(question.Id.Value)
                                  ?? throw new KeyNotFoundException($"Question with ID {question.Id.Value} not found");
            }

            quizQuestions.Add(new QuizQuestion
            {
                Question = questionEntity,
                QuestionId = questionEntity.Id,
                Order = question.Order
            });
        }

        var linkedQuizes = new List<LinkedQuiz>();
        foreach (var EntityId in createQuizDto.EntityIds)
        {
            var lesson = await uow.LessonRepository.GetByIdAsync(EntityId);
            if (lesson != null)
            {
                linkedQuizes.Add(new LinkedQuiz()
                {
                    EntityId = EntityId,
                    QuizBelong = QuizBelong.Lesson
                });
                continue;
            }
            var unit = await uow.UnitRepository.GetByIdAsync(EntityId);
            if (unit != null)
            {
                linkedQuizes.Add(new LinkedQuiz()
                {
                    EntityId = EntityId,
                    QuizBelong = QuizBelong.Unit
                });
                continue;
            }
            var subject = await uow.SubjectRepository.GetByIdAsync(EntityId);
            if (subject != null)
            {
                linkedQuizes.Add(new LinkedQuiz()
                {
                    EntityId = EntityId,
                    QuizBelong = QuizBelong.Subject
                });
                continue;
            }
        }

        var quiz = new Quiz()
        {
            TeacherId = createQuizDto.TeacherId,
            QuizQuestions = quizQuestions,
            LinkedQuizes = linkedQuizes,
            TimeExpiration = createQuizDto.TimeExpiration,
            CreatedAt = DateTime.UtcNow,
        };
        await uow.QuizRepository.AddAsync(quiz);
        await uow.CompleteAsync();
        return quiz.Id;
    }

    public async Task DeleteAsync(DeleteQuizDto deleteQuizDto)
    {
        // 1. Load the quiz with all related data
        var spec = new BaseSpecification<Quiz>(x => x.Id == deleteQuizDto.Id)
            .Include(x => x.LinkedQuizes)
            .Include(x => x.QuizQuestions)
                .ThenInclude(q => q.QuizQuestions, q => q.Question)
            .Include("QuizQuestions.Question.Answers")
            .Include("QuizQuestions.Question.QuestionLessons");

        var quiz = (await uow.QuizRepository.GetBySpecAsync(spec)).FirstOrDefault();

        if (quiz == null)
            throw new Exception("Quiz not found");

        // 2. Delete LinkedQuizes
        if (quiz.LinkedQuizes.Any())
        {
            foreach (var linkedQuiz in quiz.LinkedQuizes.ToList())
            {
                uow.LinkedQuizRepository.Delete(linkedQuiz);
            }
        }

        // 3. Delete related Questions and their dependencies
        if (quiz.QuizQuestions?.Any() == true)
        {
            foreach (var question in quiz.QuizQuestions.Select(qq => qq.Question).Where(q => q is not null).ToList()!)
            {
                // Delete QuestionLessons
                if (question.QuestionLessons.Any())
                {
                    foreach (var ql in question.QuestionLessons.ToList())
                    {
                        await uow.QuestionLessonRepository.DeleteAsync(ql);
                    }
                }
            }
        }

        quiz.QuizQuestions?.Clear();

        // 4. Delete the Quiz itself
        await uow.QuizRepository.DeleteAsync(quiz);

        // 5. Commit all changes
        await uow.CompleteAsync();
    }



    public async Task<Guid> UpdateAsync(UpdateQuizDto updateQuizDto)
    {
        // 1. Load the quiz with its relations
        var spec = new BaseSpecification<Quiz>(x => x.Id == updateQuizDto.Id)
            .Include(x => x.LinkedQuizes)
            .Include(x => x.QuizQuestions)
                .ThenInclude(q => q.QuizQuestions, q => q.Question)
            .Include("QuizQuestions.Question.Answers")
            .Include("QuizQuestions.Question.QuestionLessons");

        var quiz = (await uow.QuizRepository.GetBySpecAsync(spec)).FirstOrDefault();

        if (quiz == null)
            throw new Exception("Quiz not found");

        // 2. Update basic properties
        quiz.TimeExpiration = updateQuizDto.TimeExpiration;
        quiz.TeacherId = updateQuizDto.TeacherId;
        quiz.UpdatedAt = DateTime.UtcNow;

        // 3. Update LinkedQuizes
        quiz.LinkedQuizes.Clear();
        foreach (var entityId in updateQuizDto.EntityIds)
        {
            var lesson = await uow.LessonRepository.GetByIdAsync(entityId);
            if (lesson != null)
            {
                quiz.LinkedQuizes.Add(new LinkedQuiz()
                {
                    EntityId = entityId,
                    QuizBelong = QuizBelong.Lesson
                });
                continue;
            }
            var unit = await uow.UnitRepository.GetByIdAsync(entityId);
            if (unit != null)
            {
                quiz.LinkedQuizes.Add(new LinkedQuiz()
                {
                    EntityId = entityId,
                    QuizBelong = QuizBelong.Unit
                });
                continue;
            }
            var subject = await uow.SubjectRepository.GetByIdAsync(entityId);
            if (subject != null)
            {
                quiz.LinkedQuizes.Add(new LinkedQuiz()
                {
                    EntityId = entityId,
                    QuizBelong = QuizBelong.Subject
                });
                continue;
            }
        }

        // 4. Update Questions and Answers
        quiz.QuizQuestions ??= [];
        quiz.QuizQuestions.Clear();

        foreach (var questionDto in updateQuizDto.QuestionDtos)
        {
            Question questionEntity;

            if (questionDto.Id.HasValue)
            {
                var existingQuestion = quiz.QuizQuestions
                    .FirstOrDefault(q => q.QuestionId == questionDto.Id.Value)?
                    .Question
                    ?? await uow.QuestionRepository.GetByIdAsync(questionDto.Id.Value, q => q.QuestionLessons, q => q.Answers);

                if (existingQuestion == null)
                {
                    throw new KeyNotFoundException($"Question with ID {questionDto.Id.Value} not found");
                }

                existingQuestion.Title = questionDto.Title;
                existingQuestion.Description = questionDto.Description;
                existingQuestion.Hint = questionDto.Hint;

                existingQuestion.QuestionLessons ??= new List<QuestionLesson>();
                existingQuestion.QuestionLessons.Clear();
                foreach (var lessonId in questionDto.LessonIds)
                {
                    existingQuestion.QuestionLessons.Add(new QuestionLesson
                    {
                        LessonId = lessonId,
                        QuestionId = existingQuestion.Id,
                    });
                }

                existingQuestion.Answers ??= new List<Answer>();
                existingQuestion.Answers.Clear();
                foreach (var answerDto in questionDto.Answers)
                {
                    existingQuestion.Answers.Add(new Answer
                    {
                        Title = answerDto.Title,
                        QuistionId = existingQuestion.Id,
                        IsCorrect = answerDto.IsCorrect,

                    });
                }

                questionEntity = existingQuestion;
            }
            else
            {
                var newAnswers = questionDto.Answers.Select(a => new Answer
                {
                    Title = a.Title,
                    IsCorrect = a.IsCorrect
                }).ToList();

                var newQuestion = new Question
                {
                    Id = Guid.NewGuid(),
                    Title = questionDto.Title,
                    Description = questionDto.Description,
                    Hint = questionDto.Hint,
                    Answers = newAnswers
                };

                newQuestion.QuestionLessons = questionDto.LessonIds.Select(lid => new QuestionLesson
                {
                    LessonId = lid,
                    QuestionId = newQuestion.Id,
                }).ToList();

                questionEntity = newQuestion;
            }

            quiz.QuizQuestions.Add(new QuizQuestion
            {
                Question = questionEntity,
                QuestionId = questionEntity.Id,
                Order = questionDto.Order
            });
        }

        // 5. Save
        uow.QuizRepository.Update(quiz);
        await uow.CompleteAsync();

        return quiz.Id;
    }

    private async Task PopulateLinkedQuizNamesAsync(IEnumerable<Quiz> quizzes, CancellationToken ct)
    {
        var linked = quizzes?
            .Where(q => q?.LinkedQuizes is not null)
            .SelectMany(q => q.LinkedQuizes!)
            .ToList();

        if (linked is null || linked.Count == 0)
        {
            return;
        }

        var lessonIds = linked.Where(l => l.QuizBelong == QuizBelong.Lesson).Select(l => l.EntityId).Distinct().ToList();
        var unitIds = linked.Where(l => l.QuizBelong == QuizBelong.Unit).Select(l => l.EntityId).Distinct().ToList();
        var subjectIds = linked.Where(l => l.QuizBelong == QuizBelong.Subject).Select(l => l.EntityId).Distinct().ToList();

        var lessonNames = lessonIds.Count > 0
            ? (await uow.LessonRepository.GetByIdsAsync(lessonIds)).ToDictionary(x => x.Id, x => x.Name ?? string.Empty)
            : new Dictionary<Guid, string>();

        var unitNames = unitIds.Count > 0
            ? (await uow.UnitRepository.GetByIdsAsync(unitIds)).ToDictionary(x => x.Id, x => x.Name ?? string.Empty)
            : new Dictionary<Guid, string>();

        var subjectNames = subjectIds.Count > 0
            ? (await uow.SubjectRepository.GetByIdsAsync(subjectIds)).ToDictionary(x => x.Id, x => x.Name ?? string.Empty)
            : new Dictionary<Guid, string>();

        foreach (var lq in linked)
        {
            switch (lq.QuizBelong)
            {
                case QuizBelong.Lesson:
                    if (lessonNames.TryGetValue(lq.EntityId, out var lessonName))
                        lq.Name = lessonName;
                    break;
                case QuizBelong.Unit:
                    if (unitNames.TryGetValue(lq.EntityId, out var unitName))
                        lq.Name = unitName;
                    break;
                case QuizBelong.Subject:
                    if (subjectNames.TryGetValue(lq.EntityId, out var subjectName))
                        lq.Name = subjectName;
                    break;
            }
        }
    }

    private static void StripCircularReferences(IEnumerable<Quiz> quizzes)
    {
        foreach (var quiz in quizzes.Where(q => q is not null))
        {
            if (quiz.LinkedQuizes is not null)
            {
                foreach (var linked in quiz.LinkedQuizes)
                {
                    linked.Quiz = null!; // break back-reference cycle
                }
            }

            if (quiz.QuizQuestions is null)
            {
                continue;
            }

            foreach (var quizQuestion in quiz.QuizQuestions)
            {
                quizQuestion.Quiz = null!;
                var question = quizQuestion.Question;
                if (question is null)
                {
                    continue;
                }

                question.QuizQuestions = [];

                if (question.Answers is not null)
                {
                    foreach (var answer in question.Answers)
                    {
                        answer.Quistion = null!; // break back-reference cycle
                    }
                }

                if (question.QuestionLessons is not null)
                {
                    foreach (var questionLesson in question.QuestionLessons)
                    {
                        questionLesson.Question = null!; // break back-reference cycle
                    }
                }
            }
        }
    }

    private async Task ApplyStudentProgressAsync(IEnumerable<Quiz> quizzes, Guid? studentId, CancellationToken ct)
    {
        if (studentId is null)
        {
            return;
        }

        var studentGuid = studentId.Value;

        var quizList = quizzes?
            .Where(q => q is not null)
            .ToList();

        if (quizList is null || quizList.Count == 0)
        {
            return;
        }

        var quizIds = quizList
            .Select(q => q.Id)
            .Distinct()
            .ToList();

        if (quizIds.Count == 0)
        {
            return;
        }

        var spec = new BaseSpecification<StudentQuizQuestion>(sqq =>
            sqq.StudentId == studentGuid && quizIds.Contains(sqq.QuizId));

        var entries = await uow.StudentQuizQuestion.ListAsync(spec, ct);

        var grouped = entries
            .GroupBy(entry => entry.QuizId)
            .ToDictionary(
                g => g.Key,
                g => new
                {
                    SolvedCount = g.Count(),
                    TimeSpent = g.Sum(x => x.TimeSpentSeconds)
                });

        foreach (var quiz in quizList)
        {
            var totalQuestions = quiz.QuizQuestions?.Count ?? 0;

            if (grouped.TryGetValue(quiz.Id, out var stats))
            {
                var solvedPercentage = totalQuestions == 0
                    ? 0
                    : Math.Round((double)stats.SolvedCount / totalQuestions * 100, 2);

                quiz.StudentProgress = new QuizStudentProgress
                {
                    IsSolved = totalQuestions > 0 && stats.SolvedCount >= totalQuestions,
                    SolvedPercentage = solvedPercentage,
                    TimeSpentSeconds = stats.TimeSpent
                };
            }
            else
            {
                quiz.StudentProgress = QuizStudentProgress.Empty();
            }
        }
    }

    private async Task<HashSet<Guid>> GetPurchasedSubjectIdsAsync(Guid studentId, CancellationToken ct)
    {
        var studentQrSpec = new BaseSpecification<StudentQrCode>(sqc => sqc.StudentId == studentId)
            .Include(sqc => sqc.QrCode)
            .ApplyNoTracking();

        var studentQrCodes = await uow.StudentQrCodeRepository.ListAsync(studentQrSpec, ct);

        var purchasedSubjectIds = studentQrCodes
            .Where(sqc => sqc.QrCode is not null && sqc.QrCode.EntityIds is not null)
            .SelectMany(sqc => sqc.QrCode!.EntityIds)
            .Where(id => id != Guid.Empty)
            .ToHashSet();

        return purchasedSubjectIds;
    }

    private static void ApplyStudentPurchase(IEnumerable<Quiz> quizzes, HashSet<Guid>? purchasedSubjectIds)
    {
        if (purchasedSubjectIds is null || purchasedSubjectIds.Count == 0)
        {
            return;
        }

        foreach (var quiz in quizzes.Where(q => q is not null))
        {
            quiz.IsPurchased = quiz.LinkedQuizes?
                .Any(lq => lq.QuizBelong == QuizBelong.Subject && purchasedSubjectIds.Contains(lq.EntityId))
                ?? false;
        }
    }
}








