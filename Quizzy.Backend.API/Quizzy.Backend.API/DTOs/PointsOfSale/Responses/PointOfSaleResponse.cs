using Quizzy.Backend.Core.Entities;

namespace Quizzy.Backend.API.DTOs.PointsOfSale.Responses;

public class PointOfSaleResponse
{
    public Guid Id { get; set; }
    public string? Name { get; set; }
    public string? Location { get; set; }
    public int QrCodeCount { get; set; }

    public static PointOfSaleResponse Transform(PointOfSale pointOfSale)
    {
        return new PointOfSaleResponse
        {
            Id = pointOfSale.Id,
            Name = pointOfSale.Name,
            Location = pointOfSale.Location,
            QrCodeCount = pointOfSale.QrCodes?.Count(qc => qc.DeletedAt == null) ?? 0
        };
    }
}





