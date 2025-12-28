namespace Quizzy.Backend.API.DTOs.Lesson.Responses;
using Quizzy.Backend.Core.Entities;


public class LessonResponse
{
    public Guid Id { get; set; }
    public required string Name { get; set; }
    public required string Description { get; set; }
    public Guid UnitId { get; set; }
   


    public static LessonResponse Transform(Lesson lesson)
    {
        return new LessonResponse
        {
            Name = lesson.Name,
            Description = lesson.Description,
            UnitId = lesson.UnitId ,
            Id = lesson.Id
        };

    }
}
