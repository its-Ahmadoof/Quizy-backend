using QRCoder;
using Quizzy.Backend.Service.IServices;
using System.Drawing;
using System.Drawing.Imaging;

namespace Quizzy.Backend.Service.Services;

/// <summary>
/// Service for generating QR code images using QRCoder library
/// </summary>
public class QrCodeImageService : IQrCodeImageService
{
    public async Task<byte[]> GenerateQrCodeImageAsync(string qrCodeText, int size = 300)
    {
        return await Task.Run(() =>
        {
            var qrGenerator = new QRCodeGenerator();
            var qrCodeData = qrGenerator.CreateQrCode(qrCodeText, QRCodeGenerator.ECCLevel.Q);
            
            // Use PngByteQRCode for direct PNG byte generation
            var pngQrCode = new PngByteQRCode(qrCodeData);
            var qrCodeBytes = pngQrCode.GetGraphic(20);
            
            // If size is different from default, resize the image
            if (size != 300)
            {
                using var originalImage = Image.FromStream(new MemoryStream(qrCodeBytes));
                using var resizedImage = new Bitmap(size, size);
                using var graphics = Graphics.FromImage(resizedImage);
                graphics.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.HighQuality;
                graphics.PixelOffsetMode = System.Drawing.Drawing2D.PixelOffsetMode.HighQuality;
                graphics.CompositingQuality = System.Drawing.Drawing2D.CompositingQuality.HighQuality;
                graphics.DrawImage(originalImage, 0, 0, size, size);
                
                using var ms = new MemoryStream();
                resizedImage.Save(ms, ImageFormat.Png);
                return ms.ToArray();
            }
            
            return qrCodeBytes;
        });
    }
}

