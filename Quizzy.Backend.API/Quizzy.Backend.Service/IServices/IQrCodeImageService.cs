namespace Quizzy.Backend.Service.IServices;

/// <summary>
/// Service for generating QR code images
/// </summary>
public interface IQrCodeImageService
{
    /// <summary>
    /// Generates a QR code image as a byte array
    /// </summary>
    /// <param name="qrCodeText">The text to encode in the QR code</param>
    /// <param name="size">The size of the QR code image in pixels (default: 300)</param>
    /// <returns>Byte array representing the QR code image (PNG format)</returns>
    Task<byte[]> GenerateQrCodeImageAsync(string qrCodeText, int size = 300);
}





