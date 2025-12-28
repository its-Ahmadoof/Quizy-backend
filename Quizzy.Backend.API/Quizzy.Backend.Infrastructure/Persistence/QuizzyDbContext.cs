using Microsoft.EntityFrameworkCore;
using Quizzy.Backend.Core.Entities;
using System.Linq.Expressions;
using Quizzy.Backend.Core.Common;
using Quizzy.Backend.Core.Enum;

namespace Quizzy.Backend.Infrastructure.Persistence;

public class QuizzyDbContext(DbContextOptions<QuizzyDbContext> options) : DbContext(options)
{
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        ApplyDeleteQueryFilter(modelBuilder);

        // Configure TPT (Table Per Type) inheritance
        modelBuilder.Entity<User>().ToTable("Users");
        modelBuilder.Entity<Student>().ToTable("Students");
        modelBuilder.Entity<Teacher>().ToTable("Teachers");
        modelBuilder.Entity<Admin>().ToTable("Admins");

        // Ensure Role column exists in all tables for TPT
        // Role should match the entity type for data integrity
        modelBuilder.Entity<User>()
            .HasIndex(u => u.Email)
            .IsUnique();

        // Soft delete: No database-level cascade needed - all deletes are soft
        modelBuilder.Entity<User>()
            .HasMany(u => u.Devices)
            .WithOne(d => d.User!)
            .HasForeignKey(d => d.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<UserDevice>(entity =>
        {
            entity.Property(d => d.DeviceToken)
                .IsRequired();

            entity.HasIndex(d => d.DeviceToken)
                .IsUnique();
        });

        modelBuilder.Entity<Notification>(entity =>
        {
            entity.Property(n => n.Title)
                .IsRequired()
                .HasMaxLength(200);

            entity.Property(n => n.Body)
                .IsRequired();

            // Soft delete: No database-level cascade needed
            entity.HasMany(n => n.Targets)
                .WithOne(t => t.Notification!)
                .HasForeignKey(t => t.NotificationId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<NotificationTarget>(entity =>
        {
            // Soft delete: No database-level cascade needed - all deletes are soft
            // Foreign keys remain intact even when entities are soft deleted
            entity.HasOne(t => t.User)
                .WithMany(u => u.NotificationTargets)
                .HasForeignKey(t => t.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(t => t.UserDevice)
                .WithMany(d => d.NotificationTargets)
                .HasForeignKey(t => t.UserDeviceId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<StudentQuizQuestion>(entity =>
        {
            // Soft delete: No database-level cascade needed - all deletes are soft
            entity.HasOne(sqq => sqq.Student)
                .WithMany()
                .HasForeignKey(sqq => sqq.StudentId)
                .OnDelete(DeleteBehavior.NoAction);

            entity.HasOne(sqq => sqq.Quiz)
                .WithMany(q => q.StudentQuizQuestions)
                .HasForeignKey(sqq => sqq.QuizId)
                .OnDelete(DeleteBehavior.NoAction);

            entity.HasOne(sqq => sqq.Question)
                .WithMany()
                .HasForeignKey(sqq => sqq.QuestionId)
                .OnDelete(DeleteBehavior.NoAction);

            entity.HasOne(sqq => sqq.Answer)
                .WithMany()
                .HasForeignKey(sqq => sqq.AnswerId)
                .OnDelete(DeleteBehavior.NoAction);

            entity.Property(sqq => sqq.TimeSpentSeconds)
                .HasDefaultValue(0);
                });

        // Quiz relationships - Soft delete: No database-level cascade
        modelBuilder.Entity<Quiz>(entity =>
        {
            entity.HasOne(q => q.Teacher)
                .WithMany()
                .HasForeignKey(q => q.TeacherId)
                .OnDelete(DeleteBehavior.NoAction);

            entity.HasMany(q => q.LinkedQuizes)
                .WithOne(lq => lq.Quiz)
                .HasForeignKey(lq => lq.QuizId)
                .OnDelete(DeleteBehavior.NoAction);
        });

        modelBuilder.Entity<QuizQuestion>(entity =>
        {
            entity.ToTable("QuestionQuiz");
            entity.HasKey(qq => new { qq.QuestionId, qq.QuizId });

            entity.Property(qq => qq.Order)
                .HasDefaultValue(0);

            entity.HasOne(qq => qq.Quiz)
                .WithMany(q => q.QuizQuestions)
                .HasForeignKey(qq => qq.QuizId)
                .OnDelete(DeleteBehavior.NoAction);

            entity.HasOne(qq => qq.Question)
                .WithMany(q => q.QuizQuestions)
                .HasForeignKey(qq => qq.QuestionId)
                .OnDelete(DeleteBehavior.NoAction);
        });

        // Answer relationships - Soft delete: No database-level cascade
        modelBuilder.Entity<Answer>(entity =>
        {
            entity.HasOne(a => a.Quistion)
                .WithMany(q => q.Answers)
                .HasForeignKey(a => a.QuistionId)
                .OnDelete(DeleteBehavior.NoAction);
        });

        // QuestionLesson relationships - Soft delete: No database-level cascade
        modelBuilder.Entity<QuestionLesson>(entity =>
        {
            entity.HasOne(ql => ql.Question)
                .WithMany(q => q.QuestionLessons)
                .HasForeignKey(ql => ql.QuestionId)
                .OnDelete(DeleteBehavior.NoAction);

            entity.HasOne(ql => ql.Lesson)
                .WithMany(l => l.QuestionLessons)
                .HasForeignKey(ql => ql.LessonId)
                .OnDelete(DeleteBehavior.NoAction);
        });

        // Lesson relationships - Soft delete: No database-level cascade
        modelBuilder.Entity<Lesson>(entity =>
        {
            entity.HasOne(l => l.Unit)
                .WithMany(u => u.Lessons)
                .HasForeignKey(l => l.UnitId)
                .OnDelete(DeleteBehavior.NoAction);
        });

        // Unit relationships - Soft delete: No database-level cascade
        modelBuilder.Entity<Unit>(entity =>
        {
            entity.HasOne(u => u.Subject)
                .WithMany()
                .HasForeignKey(u => u.SubjectId)
                .OnDelete(DeleteBehavior.NoAction);
        });

        // ClassSubject relationships - Soft delete: No database-level cascade
        modelBuilder.Entity<ClassSubject>(entity =>
        {
            entity.HasOne(cs => cs.Class)
                .WithMany(c => c.ClassSubjects)
                .HasForeignKey(cs => cs.ClassId)
                .OnDelete(DeleteBehavior.NoAction);

            entity.HasOne(cs => cs.Subject)
                .WithMany(s => s.ClassSubjects)
                .HasForeignKey(cs => cs.SubjectId)
                .OnDelete(DeleteBehavior.NoAction);
        });

        // TeacherClassSubject relationships - Soft delete: No database-level cascade
        modelBuilder.Entity<TeacherClassSubject>(entity =>
        {
            entity.HasOne(tcs => tcs.Teacher)
                .WithMany(t => t.TeacherSubjects)
                .HasForeignKey(tcs => tcs.TeacherId)
                .OnDelete(DeleteBehavior.NoAction);

            entity.HasOne(tcs => tcs.ClassSubject)
                .WithMany(cs => cs.TeacherClassSubjects)
                .HasForeignKey(tcs => tcs.ClassSubjectId)
                .OnDelete(DeleteBehavior.NoAction);
        });

        // PointOfSale relationships - Soft delete: No database-level cascade
        modelBuilder.Entity<PointOfSale>(entity =>
        {
            entity.HasMany(pos => pos.QrCodes)
                .WithOne(qc => qc.PointOfSale)
                .HasForeignKey(qc => qc.PointOfSaleId)
                .OnDelete(DeleteBehavior.NoAction);
        });

        // QrCode relationships and constraints - Soft delete: No database-level cascade
        modelBuilder.Entity<QrCode>(entity =>
        {
            entity.HasOne(qc => qc.PointOfSale)
                .WithMany(pos => pos.QrCodes)
                .HasForeignKey(qc => qc.PointOfSaleId)
                .OnDelete(DeleteBehavior.NoAction);

            // Enforce that QrCodeType is always Subject
            entity.Property(qc => qc.QrCodeType)
                .HasDefaultValue(QrType.Subject);

            // Add check constraint to ensure QrCodeType is Subject
            entity.HasCheckConstraint("CK_QrCode_Type", "QrCodeType = 3"); // QrType.Subject = 3

            // Ensure Code is unique
            entity.HasIndex(qc => qc.Code)
                .IsUnique()
                .HasFilter("[Code] IS NOT NULL");
        });

        // StudentQrCode relationships - Soft delete: No database-level cascade
        // Enforce that a QR code can be assigned to only one student
        modelBuilder.Entity<StudentQrCode>(entity =>
        {
            entity.HasOne(sqc => sqc.Student)
                .WithMany()
                .HasForeignKey(sqc => sqc.StudentId)
                .OnDelete(DeleteBehavior.NoAction);

            entity.HasOne(sqc => sqc.QrCode)
                .WithMany(qc => qc.StudentQrCodes)
                .HasForeignKey(sqc => sqc.QrCodeId)
                .OnDelete(DeleteBehavior.NoAction);

            // Ensure a QR code can be assigned to only one student
            entity.HasIndex(sqc => sqc.QrCodeId)
                .IsUnique()
                .HasFilter("[DeletedAt] IS NULL");
        });

        // Note: TPT (Table Per Type) inheritance relationships (Student/Teacher/Admin → User)
        // are handled automatically by EF Core and don't need explicit delete behavior configuration
        // They share the same primary key (Id), so delete behavior doesn't apply in the same way

        base.OnModelCreating(modelBuilder);
    }

    private static void ApplyDeleteQueryFilter(ModelBuilder modelBuilder)
    {
        foreach (var entityType in modelBuilder.Model.GetEntityTypes())
        {
            // Skip abstract classes and derived types
            if (!typeof(BaseEntity).IsAssignableFrom(entityType.ClrType))
                continue;

            // Skip derived types (they inherit filters from their base)
            var baseType = entityType.BaseType;
            if (baseType != null && typeof(BaseEntity).IsAssignableFrom(baseType.ClrType))
                continue;

            // Apply filter only to root entity types
            var parameter = Expression.Parameter(entityType.ClrType, "e");
            var deletedAtProperty = Expression.Property(parameter, nameof(BaseEntity.DeletedAt));
            var nullConstant = Expression.Constant(null, typeof(DateTime?));
            var body = Expression.Equal(deletedAtProperty, nullConstant);
            var lambda = Expression.Lambda(body, parameter);

            modelBuilder.Entity(entityType.ClrType).HasQueryFilter(lambda);
        }
    }
    public DbSet<User> Users => Set<User>();
    public DbSet<Student> Students => Set<Student>();
    public DbSet<Teacher> Teachers => Set<Teacher>();
    public DbSet<Admin> Admins => Set<Admin>();
    public DbSet<Class> Classes => Set<Class>();
    public DbSet<Subject> Subjects => Set<Subject>();
    public DbSet<TeacherClassSubject> TeacherSubjects => Set<TeacherClassSubject>();
    public DbSet<ClassSubject> ClassSubjects => Set<ClassSubject>();
    public DbSet<Unit> Units => Set<Unit>();
    public DbSet<Lesson> Lessons => Set<Lesson>();
    public DbSet<Quiz> Quizes => Set<Quiz>();
    public DbSet<LinkedQuiz> LinkedQuizes => Set<LinkedQuiz>();
    public DbSet<Question> Questions => Set<Question>();
    public DbSet<QuizQuestion> QuizQuestions => Set<QuizQuestion>();
    public DbSet<Answer> Answers => Set<Answer>();
    public DbSet<StudentQuizQuestion> StudentQuizQuestion => Set<StudentQuizQuestion>();
    public DbSet<QrCode> QrCodes => Set<QrCode>();
    public DbSet<StudentQrCode> StudentQrCode => Set<StudentQrCode>();
    public DbSet<PointOfSale> PointOfSales => Set<PointOfSale>();
    public DbSet<TelegramConversationState> TelegramConversationStates => Set<TelegramConversationState>();
    public DbSet<Notification> Notifications => Set<Notification>();
    public DbSet<NotificationTarget> NotificationTargets => Set<NotificationTarget>();
    public DbSet<UserDevice> UserDevices => Set<UserDevice>();
}
