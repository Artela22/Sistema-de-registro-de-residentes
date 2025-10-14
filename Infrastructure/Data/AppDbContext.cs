using Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System.IO;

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
                // Buscar el archivo desde la raíz de la solución
                var basePath = Path.GetFullPath(Path.Combine(Directory.GetCurrentDirectory(), ".."));
                var configPath = Path.Combine(basePath, "Infrastructure", "Config", "DatabaseConfig.json");

                var config = new ConfigurationBuilder()
                    .AddJsonFile(configPath, optional: false)
                    .Build();

                var connectionString = config["DatabaseSettings:ConnectionString"];
                optionsBuilder.UseSqlServer(connectionString);
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Tablas
            modelBuilder.Entity<RegistroResidente>().ToTable("RegistroResidentes");
            modelBuilder.Entity<ControlUsuario>().ToTable("ControlUsuarios");

            // Índices y restricciones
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
