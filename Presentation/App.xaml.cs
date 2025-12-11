using System;
using System.Windows;
using Infrastructure.Data;
using Infrastructure.Repositories;
using Core.Services;

namespace Presentation
{
    public partial class App : Application
    {
        protected override async void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            // Crear usuarios iniciales
           //wait CrearUsuariosInicialesAsync();

            // Abrir ventana principal
            new MainWindow().Show();
        }

        private async System.Threading.Tasks.Task CrearUsuariosInicialesAsync()
        {
            // Usuarios a crear
            const string adminUser = "Admin";
            const string adminPwd = "admin123";

            const string guardUser = "Guardia";
            const string guardPwd = "guard123";

            const string jeanneUser = "Jeanne";
            const string jeannePwd = "admin"; // ← nueva contraseña

            try
            {
                var factory = new AppDbContextFactory();
                using var ctx = factory.CreateDbContext(Array.Empty<string>());

                var userRepo = new UserRepository(ctx);
                var authService = new AuthService(userRepo);

                // Crear Admin si no existe
                if (!await userRepo.ExistsNombreCuentaAsync(adminUser))
                    await authService.CrearUsuarioAsync(adminUser, adminPwd, "ADMIN", true);

                // Crear Guardia si no existe
                if (!await userRepo.ExistsNombreCuentaAsync(guardUser))
                    await authService.CrearUsuarioAsync(guardUser, guardPwd, "GUARDIA", true);

                // Crear Jeanne si no existe
                if (!await userRepo.ExistsNombreCuentaAsync(jeanneUser))
                    await authService.CrearUsuarioAsync(jeanneUser, jeannePwd, "ADMIN", true);

            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al crear usuarios iniciales:\n{ex.Message}",
                    "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}


