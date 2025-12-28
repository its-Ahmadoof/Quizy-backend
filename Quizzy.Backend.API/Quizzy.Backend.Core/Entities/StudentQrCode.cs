using Quizzy.Backend.Core.Common;

namespace Quizzy.Backend.Core.Entities;

public class StudentQrCode : BaseEntity
{
    public Guid QrCodeId { get; set; }
    public QrCode QrCode { get; set; } = null!;

    public Guid StudentId { get; set; }
    public Student Student { get; set; } = null!;
}