using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Media.Imaging;

namespace Presentation.Services
{
    // Handles saving, replacing, reading and deleting resident photos on disk.
    // Stores files under %LOCALAPPDATA%\ResidentesLite\Fotos (by default).
    public class ImageStorageService
    {
        private readonly string _baseFolder;

        public ImageStorageService(string? baseFolder = null)
        {
            var root = baseFolder ?? Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "ResidentesLite", "Fotos"
            );
            _baseFolder = root;
            Directory.CreateDirectory(_baseFolder);
        }

        // Save bytes as photo: returns final absolute path.
        // If suggestedExtension is null, tries to detect it; defaults to .jpg.
        // overwrite=true replaces existing file with same cedula.
        public string SavePhoto(byte[] bytes, string cedula, string? suggestedExtension = null, bool overwrite = true)
        {
            if (bytes == null || bytes.Length == 0) throw new ArgumentException("Empty photo bytes.");
            if (string.IsNullOrWhiteSpace(cedula)) throw new ArgumentException("Cedula is required.");

            var safeName = SanitizeFileName(cedula);
            var ext = NormalizeExtension(suggestedExtension) ?? DetectExtension(bytes) ?? ".jpg";
            var finalPath = Path.Combine(_baseFolder, safeName + ext);

            // write to temp then atomic move to avoid partial writes/locks
            var tmp = Path.Combine(_baseFolder, Guid.NewGuid().ToString("N") + ext);
            File.WriteAllBytes(tmp, bytes);

            if (overwrite && File.Exists(finalPath))
                File.Delete(finalPath);

            File.Move(tmp, finalPath);
            return finalPath;
        }

        // Async variant (UI responsive). Same semantics as SavePhoto.
        public async Task<string> SavePhotoAsync(byte[] bytes, string cedula, string? suggestedExtension = null, bool overwrite = true)
        {
            if (bytes == null || bytes.Length == 0) throw new ArgumentException("Empty photo bytes.");
            if (string.IsNullOrWhiteSpace(cedula)) throw new ArgumentException("Cedula is required.");

            var safeName = SanitizeFileName(cedula);
            var ext = NormalizeExtension(suggestedExtension) ?? DetectExtension(bytes) ?? ".jpg";
            var finalPath = Path.Combine(_baseFolder, safeName + ext);

            var tmp = Path.Combine(_baseFolder, Guid.NewGuid().ToString("N") + ext);
            using (var fs = new FileStream(tmp, FileMode.Create, FileAccess.Write, FileShare.None, 64 * 1024, useAsync: true))
            {
                await fs.WriteAsync(bytes, 0, bytes.Length);
            }

            if (overwrite && File.Exists(finalPath))
                File.Delete(finalPath);

            File.Move(tmp, finalPath);
            return finalPath;
        }

        // Replace photo: deletes old path (if any) and saves new bytes.
        public string SaveOrReplace(string cedula, byte[] newBytes, string? oldPath)
        {
            if (!string.IsNullOrWhiteSpace(oldPath))
                DeleteIfExists(oldPath);
            return SavePhoto(newBytes, cedula, null, overwrite: true);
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
                // swallow to avoid UI crashes; log if you have a logger
                return false;
            }
        }

        // Try to find an existing photo by cedula with common extensions.
        public string? TryGetExistingPath(string cedula)
        {
            if (string.IsNullOrWhiteSpace(cedula)) return null;
            var safeName = SanitizeFileName(cedula);
            foreach (var ext in new[] { ".jpg", ".jpeg", ".png", ".webp" })
            {
                var p = Path.Combine(_baseFolder, safeName + ext);
                if (File.Exists(p)) return p;
            }
            return null;
        }

        // WPF-friendly loader: loads bitmap without locking the file.
        public BitmapImage? LoadBitmapNoLock(string? path)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(path) || !File.Exists(path)) return null;
                var bmp = new BitmapImage();
                bmp.BeginInit();
                bmp.CacheOption = BitmapCacheOption.OnLoad; // read fully, do not lock
                bmp.UriSource = new Uri(path);
                bmp.EndInit();
                bmp.Freeze();
                return bmp;
            }
            catch
            {
                return null;
            }
        }

        public byte[]? TryReadAllBytes(string? path)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(path) || !File.Exists(path)) return null;
                return File.ReadAllBytes(path);
            }
            catch
            {
                return null;
            }
        }

        private static string SanitizeFileName(string input)
        {
            var invalid = Path.GetInvalidFileNameChars();
            var safe = new string((input ?? string.Empty)
                .ToCharArray()
                .Select(ch => invalid.Contains(ch) ? '_' : ch)
                .ToArray());
            return string.IsNullOrWhiteSpace(safe) ? "f" : safe;
        }

        private static string? NormalizeExtension(string? ext)
        {
            if (string.IsNullOrWhiteSpace(ext)) return null;
            ext = ext.Trim().ToLowerInvariant();
            if (!ext.StartsWith(".")) ext = "." + ext;
            return ext switch
            {
                ".jpg" => ".jpg",
                ".jpeg" => ".jpeg",
                ".png" => ".png",
                ".webp" => ".webp",
                _ => null
            };
        }

        private static string? DetectExtension(byte[] bytes)
        {
            // JPEG
            if (bytes.Length >= 2 && bytes[0] == 0xFF && bytes[1] == 0xD8) return ".jpg";
            // PNG
            if (bytes.Length >= 8 &&
                bytes[0] == 0x89 && bytes[1] == 0x50 && bytes[2] == 0x4E && bytes[3] == 0x47 &&
                bytes[4] == 0x0D && bytes[5] == 0x0A && bytes[6] == 0x1A && bytes[7] == 0x0A) return ".png";
            // WEBP (RIFF....WEBP)
            if (bytes.Length >= 12 &&
                bytes[0] == 0x52 && bytes[1] == 0x49 && bytes[2] == 0x46 && bytes[3] == 0x46 &&
                bytes[8] == 0x57 && bytes[9] == 0x45 && bytes[10] == 0x42 && bytes[11] == 0x50) return ".webp";
            return null;
        }
    }
}
