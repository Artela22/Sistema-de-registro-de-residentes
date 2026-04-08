using System;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;

namespace Presentation.Services
{
    /// <summary>
    /// Crea y valida payloads QR firmados para prevenir manipulacion de contenido.
    /// Formato: RESV1|CEDULA|TIMESTAMP_UTC|NONCE|SIG
    /// </summary>
    internal class QrSecurityService
    {
        private static readonly Regex CedulaRegex = new("^[A-Za-z0-9-]{4,20}$", RegexOptions.Compiled);
        private readonly byte[] _secretKey;

        public QrSecurityService()
        {
            _secretKey = LoadOrCreateSecret();
        }

        public string CreateSignedPayload(string cedula)
        {
            var normalizedCedula = NormalizeCedula(cedula);
            var timestamp = DateTimeOffset.UtcNow.ToUnixTimeSeconds().ToString();
            var nonce = Guid.NewGuid().ToString("N");
            var body = $"RESV1|{normalizedCedula}|{timestamp}|{nonce}";
            var signature = ComputeSignature(body);
            return $"{body}|{signature}";
        }

        public bool TryValidatePayload(string payload, out string cedula, out string error)
        {
            cedula = string.Empty;
            error = string.Empty;

            if (string.IsNullOrWhiteSpace(payload))
            {
                error = "QR vacio.";
                return false;
            }

            var parts = payload.Trim().Split('|', StringSplitOptions.TrimEntries);
            if (parts.Length != 5 || !parts[0].Equals("RESV1", StringComparison.Ordinal))
            {
                error = "Formato QR invalido.";
                return false;
            }

            var qrCedula = parts[1];
            var timestamp = parts[2];
            var nonce = parts[3];
            var signature = parts[4];

            if (!CedulaRegex.IsMatch(qrCedula))
            {
                error = "Cedula en QR invalida.";
                return false;
            }

            if (!long.TryParse(timestamp, out _))
            {
                error = "Timestamp QR invalido.";
                return false;
            }

            if (nonce.Length != 32 || !nonce.All(Uri.IsHexDigit))
            {
                error = "Nonce QR invalido.";
                return false;
            }

            var body = $"RESV1|{qrCedula}|{timestamp}|{nonce}";
            var expectedSignature = ComputeSignature(body);
            if (!ConstantTimeEquals(signature, expectedSignature))
            {
                error = "Firma QR no valida.";
                return false;
            }

            cedula = qrCedula;
            return true;
        }

        private string NormalizeCedula(string cedula)
        {
            var normalized = (cedula ?? string.Empty).Trim();
            if (!CedulaRegex.IsMatch(normalized))
                throw new ArgumentException("Cedula invalida para generar QR.");
            return normalized;
        }

        private string ComputeSignature(string data)
        {
            using var hmac = new HMACSHA256(_secretKey);
            var hash = hmac.ComputeHash(Encoding.UTF8.GetBytes(data));
            return Convert.ToHexString(hash);
        }

        private static bool ConstantTimeEquals(string a, string b)
        {
            if (string.IsNullOrWhiteSpace(a) || string.IsNullOrWhiteSpace(b))
                return false;
            var aBytes = Encoding.UTF8.GetBytes(a);
            var bBytes = Encoding.UTF8.GetBytes(b);
            return CryptographicOperations.FixedTimeEquals(aBytes, bBytes);
        }

        private static byte[] LoadOrCreateSecret()
        {
            var envSecret = Environment.GetEnvironmentVariable("RESIDENTES_QR_SECRET");
            if (!string.IsNullOrWhiteSpace(envSecret))
                return SHA256.HashData(Encoding.UTF8.GetBytes(envSecret));

            var root = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            var securityFolder = Path.Combine(root, "ResidentesLite", "Security");
            Directory.CreateDirectory(securityFolder);
            var keyPath = Path.Combine(securityFolder, "qr_signing.key");

            if (File.Exists(keyPath))
            {
                var raw = File.ReadAllBytes(keyPath);
                if (raw.Length >= 32) return raw.Take(32).ToArray();
            }

            var key = RandomNumberGenerator.GetBytes(32);
            File.WriteAllBytes(keyPath, key);
            return key;
        }
    }
}
