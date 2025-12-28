using Quizzy.Backend.Core.Entities;

namespace Quizzy.Backend.Service.IServices;

/// <summary>
/// Service for generating PDF files containing QR codes
/// </summary>
public interface IQrCodePdfService
{
    /// <summary>
    /// Generates a PDF file containing multiple QR codes
    /// </summary>
    /// <param name="qrCodes">List of QR codes to include in the PDF</param>
    /// <returns>Byte array representing the PDF file</returns>
    Task<byte[]> GeneratePdfAsync(IEnumerable<QrCode> qrCodes);
}





