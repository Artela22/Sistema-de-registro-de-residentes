using System.IO;
using Microsoft.EntityFrameworkCore;
using Infrastructure.Helpers;
using Core.Entities;

namespace Infrastructure.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<RegistroResidente> RegistroResidentes { get; set; }
        public DbSet<ControlUsuario> ControlUsuarios { get; set; }

        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options) { }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                try
                {
                    string provider = ConfigHelper.GetProvider();

                    if (provider.Equals("Sqlite", StringComparison.OrdinalIgnoreCase))
                    {
                        
                        var dbPath = Path.Combine(AppContext.BaseDirectory, "ResidentesLite.db");
#if DEBUG
                        Console.WriteLine($"[AppDbContext] DB path: {dbPath}");
#endif
                        optionsBuilder.UseSqlite($"Data Source={dbPath}");
                    }
                    else
                    {
                        
                        string connectionString = ConfigHelper.GetConnectionString();
                        optionsBuilder.UseSqlServer(connectionString);
                    }
                }
                catch (Exception ex)
                {
                    throw new InvalidOperationException(
                        $"Error al configurar la base de datos: {ex.Message}", ex);
                }
            }
        }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<RegistroResidente>().ToTable("RegistroResidentes");
            modelBuilder.Entity<ControlUsuario>().ToTable("ControlUsuarios");

            modelBuilder.Entity<ControlUsuario>()
                .HasIndex(u => u.usr_NombreCuenta)
                .IsUnique()
                .HasDatabaseName("IX_ControlUsuarios_NombreCuenta");

            modelBuilder.Entity<ControlUsuario>()
                .HasIndex(u => u.usr_Rol)
                .HasDatabaseName("IX_ControlUsuarios_Rol");

            modelBuilder.Entity<RegistroResidente>()
                .HasIndex(r => r.res_Apellido)
                .HasDatabaseName("IX_RegistroResidentes_Apellido");
        }
    }
}
