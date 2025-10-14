using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Infrastructure.Helpers;

namespace Infrastructure.Data
{
    public class AppDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
    {
        public AppDbContext CreateDbContext(string[] args)
        {
            try
            {
                string provider = ConfigHelper.GetProvider();
                string connectionString = ConfigHelper.GetConnectionString();

                var optionsBuilder = new DbContextOptionsBuilder<AppDbContext>();

                if (provider.Equals("Sqlite", StringComparison.OrdinalIgnoreCase))
                    optionsBuilder.UseSqlite(connectionString);
                else
                    optionsBuilder.UseSqlServer(connectionString);

#if DEBUG
                Console.WriteLine($"[AppDbContextFactory] Usando proveedor: {provider}");
                Console.WriteLine($"[AppDbContextFactory] Cadena: {connectionString}");
#endif

                return new AppDbContext(optionsBuilder.Options);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Error al crear el contexto de base de datos: {ex.Message}", ex);
            }
        }
    }
}
