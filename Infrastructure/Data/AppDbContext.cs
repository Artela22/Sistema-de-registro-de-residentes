using Core.Entities;
using Microsoft.EntityFrameworkCore;
using Infrastructure.Helpers;
using System;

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
                    string connectionString = ConfigHelper.GetConnectionString();

                    if (provider.Equals("Sqlite", StringComparison.OrdinalIgnoreCase))
                        optionsBuilder.UseSqlite(connectionString);
                    else
                        optionsBuilder.UseSqlServer(connectionString);
                }
                catch (Exception ex)
                {
                    throw new InvalidOperationException($"Error al configurar la base de datos: {ex.Message}", ex);
                }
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
