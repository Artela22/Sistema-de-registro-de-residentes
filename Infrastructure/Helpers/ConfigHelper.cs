using System;
using System.IO;
using Microsoft.Extensions.Configuration;

namespace Infrastructure.Helpers
{
    public static class ConfigHelper
    {
        private static IConfigurationRoot? _configuration;

        public static string GetConnectionString()
        {
            EnsureConfigurationLoaded();
            var connection = _configuration?["DatabaseSettings:ConnectionString"];
            if (string.IsNullOrWhiteSpace(connection))
                throw new InvalidOperationException("No se encontró la cadena de conexión en DatabaseConfig.json.");

            return connection!;
        }

        public static string GetProvider()
        {
            EnsureConfigurationLoaded();
            return _configuration?["DatabaseSettings:Provider"] ?? "SqlServer";
        }

        private static void EnsureConfigurationLoaded()
        {
            if (_configuration != null)
                return;

            string baseDir = AppContext.BaseDirectory;
            string[] possiblePaths =
            {
                Path.Combine(baseDir, "DatabaseConfig.json"),
                Path.Combine(baseDir, "Config", "DatabaseConfig.json")
            };

            string? foundPath = null;
            foreach (var path in possiblePaths)
            {
                if (File.Exists(path))
                {
                    foundPath = path;
                    break;
                }
            }

            // Búsqueda ascendente si no se encuentra en las rutas directas
            if (foundPath == null)
            {
                var dir = new DirectoryInfo(baseDir);
                for (int i = 0; i < 8 && dir != null; i++, dir = dir.Parent)
                {
                    var candidate = Path.Combine(dir.FullName, "Infrastructure", "Config", "DatabaseConfig.json");
                    if (File.Exists(candidate))
                    {
                        foundPath = candidate;
                        break;
                    }
                }
            }

            if (foundPath == null)
                throw new FileNotFoundException("No se encontró el archivo DatabaseConfig.json en ninguna ruta conocida.");

            _configuration = new ConfigurationBuilder()
                .AddJsonFile(foundPath, optional: false, reloadOnChange: true)
                .Build();
        }
    }
}
