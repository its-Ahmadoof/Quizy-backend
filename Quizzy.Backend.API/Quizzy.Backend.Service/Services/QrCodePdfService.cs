using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using Quizzy.Backend.Core.Entities;
using Quizzy.Backend.Service.IServices;
using Unit = QuestPDF.Infrastructure.Unit;

namespace Quizzy.Backend.Service.Services;

/// <summary>
/// Service for generating PDF files containing QR codes using QuestPDF
/// </summary>
public class QrCodePdfService(IQrCodeImageService qrCodeImageService) : IQrCodePdfService
{
    public async Task<byte[]> GeneratePdfAsync(IEnumerable<QrCode> qrCodes)
    {
        var qrCodesList = qrCodes.ToList();
        
        // Generate all QR code images first
        var qrCodeImages = new Dictionary<QrCode, byte[]>();
        foreach (var qrCode in qrCodesList)
        {
            var imageBytes = await qrCodeImageService.GenerateQrCodeImageAsync(qrCode.Code ?? string.Empty, 200);
            qrCodeImages[qrCode] = imageBytes;
        }
        
        return await Task.Run(() =>
        {
            QuestPDF.Settings.License = LicenseType.Community;
            
            var document = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(2, Unit.Centimetre);
                    
                    page.Header().Text("QR Codes").FontSize(20).Bold().AlignCenter();
                    
                    page.Content().Column(column =>
                    {
                        column.Spacing(10);
                        
                        // Group QR codes in rows of 2
                        for (int i = 0; i < qrCodesList.Count; i += 2)
                        {
                            column.Item().Row(row =>
                            {
                                var qrCode1 = qrCodesList[i];
                                var qrCode2 = i + 1 < qrCodesList.Count ? qrCodesList[i + 1] : null;
                                
                                // First QR code
                                row.RelativeItem().Border(1).Padding(10).Column(col =>
                                {
                                    var imageBytes = qrCodeImages[qrCode1];
                                    col.Item().Image(imageBytes).FitArea();
                                    col.Item().Text(qrCode1.Code ?? string.Empty).FontSize(10).AlignCenter();
                                });
                                
                                // Second QR code (if exists)
                                if (qrCode2 != null)
                                {
                                    row.RelativeItem().Border(1).Padding(10).Column(col =>
                                    {
                                        var imageBytes = qrCodeImages[qrCode2];
                                        col.Item().Image(imageBytes).FitArea();
                                        col.Item().Text(qrCode2.Code ?? string.Empty).FontSize(10).AlignCenter();
                                    });
                                }
                            });
                        }
                    });
                });
            });
            
            return document.GeneratePdf();
        });
    }
}

