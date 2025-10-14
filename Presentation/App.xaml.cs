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
           //
                                     //
                                     //   const string adminUser = "Admin";
                                     //     const string adminPwd = "admin123";   // cámbialas si quieres
                                     //    const string guardUser = "Guardia";
                                     //      const string guardPwd = "guard123";

            //      try
            //       {
            //            var factory = new AppDbContextFactory();
            //using var ctx = factory.CreateDbContext(Array.Empty<string>());
            //  var userRepo = new UserRepository(ctx);
            //    var authService = new AuthService(userRepo);

            //      if (!await userRepo.ExistsNombreCuentaAsync(adminUser))
            //  await authService.CrearUsuarioAsync(adminUser, adminPwd, "ADMIN", true);
            //
            //            if (!await userRepo.ExistsNombreCuentaAsync(guardUser))
            //                  await authService.CrearUsuarioAsync(guardUser, guardPwd, "GUARDIA", true);
            //
            //      // (opcional) Smoke test
            //      var (ok, user, err) = await authService.LoginAsync(adminUser, adminPwd);
            //       if (!ok) MessageBox.Show(err ?? "Login falló");
            //   }
            //  catch (Exception ex)
            //  {
            //      MessageBox.Show($"Error al crear usuarios iniciales:\n{ex.Message}",
            //          "Error", MessageBoxButton.OK, MessageBoxImage.Error);
        } 
        }
}

