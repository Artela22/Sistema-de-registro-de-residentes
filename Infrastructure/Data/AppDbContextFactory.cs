using System; // 👈 necesario por AppDomain / AppContext
using System.IO;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace Infrastructure.Data
{
    public class AppDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
    {
        public AppDbContext CreateDbContext(string[] args)
        {
            var configPath = FindConfigFile();

            var configuration = new ConfigurationBuilder()
                .AddJsonFile(configPath, optional: false, reloadOnChange: true)
                .Build();

            var connectionString = configuration["DatabaseSettings:ConnectionString"];

            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseSqlServer(connectionString)
                .Options;

            return new AppDbContext(options);
        }

        private static string FindConfigFile()
        {
            // 1) Intenta en el directorio de salida (si lo copiaste con "Copy if newer")
            var baseDir = AppContext.BaseDirectory;
            var direct = Path.Combine(baseDir, "DatabaseConfig.json");
            if (File.Exists(direct))
                return direct;

            // 2) Búsqueda ascendente hasta la raíz: ../Infrastructure/Config/DatabaseConfig.json
            var dir = new DirectoryInfo(baseDir);
            for (int i = 0; i < 8 && dir != null; i++, dir = dir.Parent)
            {
                var candidate = Path.Combine(dir.FullName, "Infrastructure", "Config", "DatabaseConfig.json");
                if (File.Exists(candidate))
                    return candidate;

                // Por si EF corre desde la propia carpeta de Infrastructure
                var alt = Path.Combine(dir.FullName, "Config", "DatabaseConfig.json");
                if (File.Exists(alt))
                    return alt;
            }

            throw new FileNotFoundException(
                "No se encontró 'DatabaseConfig.json'. " +
                "Marca el archivo como 'Copy if newer' o verifica la ruta: Infrastructure/Config/DatabaseConfig.json");
        }
    }
}
