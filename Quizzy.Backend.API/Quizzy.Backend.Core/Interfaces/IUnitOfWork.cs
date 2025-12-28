using Quizzy.Backend.Core.Common;

namespace Quizzy.Backend.Core.Interfaces;
public interface IUnitOfWork : IDisposable, IAsyncDisposable
{
    ITeacherRepository TeacherRepository { get; }
    IUserRepository UserRepository { get; }
    IStudentRepository StudentRepository { get; }
    IClassRepository ClassRepository { get; }
    IClassSubjectRepository ClassSubjectRepository { get; }
    ILessonRepository LessonRepository { get; }
    ILinkedQuizRepository LinkedQuizRepository { get; }
    IQrCodeRepository QrCodeRepository { get; }
    IQuestionRepository QuestionRepository { get; }
    IQuizRepository QuizRepository { get; }
    IStudentQrCodeRepository StudentQrCodeRepository { get; } 
    IStudentQuizQuestionRepository StudentQuizQuestion { get; }
    ISubjectRepository SubjectRepository { get; }
    ITeacherClassSubjectRepository TeacherClassSubjectRepository { get; }
    IUnitRepository UnitRepository { get; }
    IAnswerRepository AnswerRepository { get; }
    IQuestionLessonRepository QuestionLessonRepository { get; }
    IPointOfSaleRepository PointOfSaleRepository { get; }
    ITelegramConversationStateRepository TelegramConversationStateRepository { get; }
    Task<int> CompleteAsync(CancellationToken cancellationToken = default);
    int Complete();

    Task BeginTransactionAsync(CancellationToken cancellationToken = default);
    Task CommitTransactionAsync(CancellationToken cancellationToken = default);
    Task RollbackTransactionAsync(CancellationToken cancellationToken = default);
    IRepository<TEntity> Repository<TEntity>() where TEntity : BaseEntity;


}
