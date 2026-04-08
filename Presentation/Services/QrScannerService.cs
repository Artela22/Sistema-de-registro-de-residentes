using System;
using System.Drawing;
using ZXing;

namespace Presentation.Services
{
    internal class QrScannerService
    {
        public string? DecodeFromImage(string imagePath)
        {
            if (string.IsNullOrWhiteSpace(imagePath))
                throw new ArgumentException("La ruta de imagen es obligatoria.", nameof(imagePath));

            using var bitmap = (Bitmap)Image.FromFile(imagePath);
            var reader = new BarcodeReaderGeneric();
            var result = reader.Decode(bitmap);
            return result?.Text;
        }
    }
}
