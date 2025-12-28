using Quizzy.Backend.Core.Common;
using Quizzy.Backend.Core.Enum;

namespace Quizzy.Backend.Core.Entities;

public class QrCode : BaseEntity
{
    public string? Code { get; set; }
    public List<StudentQrCode> StudentQrCodes { get; set; } = [];
    public QrType QrCodeType { get; set; } = QrType.Subject; // Restricted to Subject only
    public List<Guid> EntityIds { get; set; } = []; // Will contain only one SubjectId
    
    // Point of Sale relationship
    public Guid? PointOfSaleId { get; set; }
    public PointOfSale? PointOfSale { get; set; }
    
    // Helper property to get the single SubjectId
    public Guid SubjectId => EntityIds.FirstOrDefault();
}