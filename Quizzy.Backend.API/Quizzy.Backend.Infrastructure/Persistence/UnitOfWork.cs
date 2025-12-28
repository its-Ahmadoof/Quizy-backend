using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.Caching.Distributed;
using Quizzy.Backend.Core.Common;
using Quizzy.Backend.Core.Interfaces;
using Quizzy.Backend.Infrastructure.Persistence.Repositories;

namespace Quizzy.Backend.Infrastructure.Persistence;
public class UnitOfWork(QuizzyDbContext context, IDistributedCache cache) : IUnitOfWork
{
    private IDbContextTransaction? _transaction;
    private bool _disposed;
    private IDictionary<Type, object> repositories = new Dictionary<Type, object>();
    private ITeacherRepository? _teacherRepository;
    private IUserRepository? _userRepository;
    private IClassRepository? classRepository;
    private ISubjectRepository? subjectRepository;
    private IClassSubjectRepository? classSubjectRepository;
    private ILessonRepository? lessonRepository;
    private IUnitRepository? unitRepository;
    private ITeacherClassSubjectRepository? teacherClassSubjectRepository;
    private IQuizRepository? quizRepository;
    private IQuestionRepository? questionRepository;
    private IAnswerRepository? answerRepository;
    private IStudentRepository? studentRepository;
    private IStudentQuizQuestionRepository? studentQuizQuestionRepository;
    private IQrCodeRepository? qrCodeRepository;
    private IStudentQrCodeRepository? studentQrCodeRepository;
    private ILinkedQuizRepository? linkedQuizRepository;
    private IQuestionLessonRepository? _questionLessonRepository;
    private IPointOfSaleRepository? pointOfSaleRepository;
    private ITelegramConversationStateRepository? telegramConversationStateRepository;


    public ITeacherRepository TeacherRepository => _teacherRepository ??= new TeacherRepository(context, cache);
    public IUserRepository UserRepository => _userRepository??= new UserRepository(context, cache);

    public IStudentRepository StudentRepository => studentRepository ??= new StudentRepository(context, cache);

    public IClassRepository ClassRepository => classRepository ??= new ClassRepository(context, cache);

    public IClassSubjectRepository ClassSubjectRepository => classSubjectRepository ??= new ClassSubjectsRepository(context, cache);
    public ILessonRepository LessonRepository => lessonRepository ??= new LessonRepository(context, cache);

    public ILinkedQuizRepository LinkedQuizRepository => linkedQuizRepository ??= new LinkedQuizRepository(context, cache);

    public IQrCodeRepository QrCodeRepository => qrCodeRepository ??= new QrCodeRepository(context, cache);

    public IQuestionRepository QuestionRepository => questionRepository ??= new QuestionRepository(context, cache);

    public IQuizRepository QuizRepository => quizRepository ??= new QuizRepository(context, cache);

    public IStudentQrCodeRepository StudentQrCodeRepository => studentQrCodeRepository ??= new StudentQrCodeRepository(context, cache);

    public IStudentQuizQuestionRepository StudentQuizQuestion => studentQuizQuestionRepository ??= new StudentQuizQuestionRepository(context, cache);

    public ISubjectRepository SubjectRepository => subjectRepository ??= new SubjectRepository(context, cache);

    public ITeacherClassSubjectRepository TeacherClassSubjectRepository => teacherClassSubjectRepository ??= new TeacherClassSubjectRepository(context, cache);

    public IUnitRepository UnitRepository => unitRepository ??= new UnitRepository(context, cache);
    public IAnswerRepository AnswerRepository => answerRepository ??= new AnswerRepository(context, cache);
    public IQuestionLessonRepository QuestionLessonRepository => _questionLessonRepository ??= new QuestionLessonRepository(context, cache);
    public IPointOfSaleRepository PointOfSaleRepository => pointOfSaleRepository ??= new PointOfSaleRepository(context, cache);
    public ITelegramConversationStateRepository TelegramConversationStateRepository => telegramConversationStateRepository ??= new TelegramConversationStateRepository(context, cache);
    public IRepository<TEntity> Repository<TEntity>() where TEntity : BaseEntity
    {
        if (repositories.TryGetValue(typeof(TEntity), out var repo))
            return (IRepository<TEntity>)repo;

        var repository = new Repository<TEntity>(context, cache);
        repositories[typeof(TEntity)] = repository;
        return repository;
    }


    public async Task BeginTransactionAsync(CancellationToken cancellationToken = default)
    {
        if (_transaction != null)
            throw new InvalidOperationException("A transaction is already in progress.");

        _transaction = await context.Database.BeginTransactionAsync(cancellationToken);
    }

    public async Task CommitTransactionAsync(CancellationToken cancellationToken = default)
    {
        if (_transaction == null)
            throw new InvalidOperationException("No transaction started. Call BeginTransactionAsync first.");

        var transaction = _transaction;
        _transaction = null; // Clear reference before operations to prevent double-dispose

        try
        {
            // Save all pending changes before committing the transaction
            await context.SaveChangesAsync(cancellationToken);
            
            // Commit the transaction
            await transaction.CommitAsync(cancellationToken);
        }
        catch
        {
            // If commit fails, rollback the transaction
            try
            {
                await transaction.RollbackAsync(cancellationToken);
            }
            catch
            {
                // If rollback fails, still dispose
            }
            throw;
        }
        finally
        {
            // Dispose the transaction
            await transaction.DisposeAsync();
        }
    }

    public async Task RollbackTransactionAsync(CancellationToken cancellationToken = default)
    {
        if (_transaction == null)
            return;

        try
        {
            await _transaction.RollbackAsync(cancellationToken);
        }
        catch
        {
            // If rollback fails, still try to dispose
        }
        finally
        {
            await _transaction.DisposeAsync();
            _transaction = null;
        }
    }

    /// <summary>
    /// Saves all pending changes synchronously. 
    /// Note: If a transaction is active, this only saves changes but does NOT commit the transaction.
    /// Use CommitTransactionAsync to commit an active transaction.
    /// </summary>
    public int Complete() => context.SaveChanges();

    /// <summary>
    /// Saves all pending changes asynchronously.
    /// Note: If a transaction is active, this only saves changes but does NOT commit the transaction.
    /// Use CommitTransactionAsync to commit an active transaction.
    /// </summary>
    public async Task<int> CompleteAsync(CancellationToken cancellationToken = default) =>
        await context.SaveChangesAsync(cancellationToken);

    #region Dispose Pattern

    protected virtual void Dispose(bool disposing)
    {
        if (!_disposed)
        {
            if (disposing)
            {
                // If there's an active transaction that wasn't committed, roll it back
                if (_transaction != null)
                {
                    try
                    {
                        _transaction.Rollback();
                    }
                    catch
                    {
                        // If rollback fails, still dispose
                    }
                    finally
                    {
                        _transaction.Dispose();
                        _transaction = null;
                    }
                }
                context.Dispose();
            }
            _disposed = true;
        }
    }

    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    public async ValueTask DisposeAsync()
    {
        if (!_disposed)
        {
            // If there's an active transaction that wasn't committed, roll it back
            if (_transaction != null)
            {
                try
                {
                    await _transaction.RollbackAsync();
                }
                catch
                {
                    // If rollback fails, still dispose
                }
                finally
                {
                    await _transaction.DisposeAsync();
                    _transaction = null;
                }
            }

            await context.DisposeAsync();
            _disposed = true;
        }

        GC.SuppressFinalize(this);
    }

    #endregion
}