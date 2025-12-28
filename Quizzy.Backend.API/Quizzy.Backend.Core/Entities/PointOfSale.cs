using Quizzy.Backend.Core.Common;

namespace Quizzy.Backend.Core.Entities;

public class PointOfSale : BaseEntity
{
    public string? Name { get; set; }
    public string? Location { get; set; }
    public List<QrCode> QrCodes { get; set; } = [];
}





