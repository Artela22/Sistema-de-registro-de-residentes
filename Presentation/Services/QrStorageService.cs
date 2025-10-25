using System;
using System.IO;
using QRCoder;

namespace Presentation.Services
{
    public class QrStorageService
    {
        private readonly string _baseFolder;

        public QrStorageService()
        {
            var root = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            _baseFolder = Path.Combine(root, "ResidentesLite", "QRCodes");
            Directory.CreateDirectory(_baseFolder);
        }

        // Genera y guarda un PNG con el contenido indicado (payload).
        // Devuelve la ruta del archivo PNG.
        public string GenerateAndSave(string cedula, string payload)
        {
            if (string.IsNullOrWhiteSpace(cedula))
                throw new ArgumentException("Cedula vacia.");
            if (string.IsNullOrWhiteSpace(payload))
                throw new ArgumentException("Payload vacio.");

            var safeName = SanitizeFileName(cedula) + ".png";
            var path = Path.Combine(_baseFolder, safeName);

            using (var generator = new QRCodeGenerator())
            using (var data = generator.CreateQrCode(payload, QRCodeGenerator.ECCLevel.M))
            using (var qr = new PngByteQRCode(data))
            {
                var bytes = qr.GetGraphic(6); // 6: pixel per module
                File.WriteAllBytes(path, bytes);
            }

            return path;
        }

        public bool DeleteIfExists(string? path)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(path)) return false;
                if (!File.Exists(path)) return false;
                File.Delete(path);
                return true;
            }
            catch
            {
                return false;
            }
        }

        private static string SanitizeFileName(string input)
        {
            var invalid = Path.GetInvalidFileNameChars();
            var safe = new string((input ?? string.Empty)
                .ToCharArray()
                .Select(ch => invalid.Contains(ch) ? '_' : ch)
                .ToArray());
            return string.IsNullOrWhiteSpace(safe) ? "qr" : safe;
        }
    }
}
