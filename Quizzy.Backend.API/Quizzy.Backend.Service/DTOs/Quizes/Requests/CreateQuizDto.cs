using Quizzy.Backend.Service.DTOs.Questions.Requests;

namespace Quizzy.Backend.Service.DTOs.Quizes.Requests;

public record CreateQuizDto(Guid TeacherId, int TimeExpiration, List<Guid> EntityIds, List<CreateQuestionDto> QuestionDtos);
public record UpdateQuizDto(Guid Id, Guid TeacherId, int TimeExpiration, List<Guid> EntityIds, List<CreateQuestionDto> QuestionDtos);
public record DeleteQuizDto(Guid Id);