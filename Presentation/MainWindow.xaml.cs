using System;
using System.Windows;
using System.Windows.Controls; // PasswordBox
using Core.Interfaces;
using Core.Services;
using Infrastructure.Data;
using Infrastructure.Repositories;
using Presentation.ViewModels;
using Presentation.Views;

namespace Presentation
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            // --- Wiring mínimo para Login ---
            var factory = new AppDbContextFactory();
            var ctx = factory.CreateDbContext(Array.Empty<string>());
            var userRepo = new UserRepository(ctx);
            var auth = new AuthService(userRepo);

            var vm = new LoginViewModel(auth);
            vm.LoginExitoso += OnLoginExitoso;

            DataContext = vm;
        }

        // Handler para sincronizar PasswordBox -> VM.Password (puntos en UI)
        private void Pwd_PasswordChanged(object sender, RoutedEventArgs e)
        {
            if (DataContext is LoginViewModel vm && sender is PasswordBox pb)
            {
                vm.Password = pb.Password;
            }
        }

        // -----------------------------------------------
        // Navegación al módulo de Residentes (post-login)
        // -----------------------------------------------
        private void OnLoginExitoso(object? sender, (string usuario, string rol) info)
        {
            try
            {
                // Capa Infra para Residentes
                var factory = new AppDbContextFactory();
                var ctx = factory.CreateDbContext(Array.Empty<string>());
                var residentRepo = new ResidentRepository(ctx);

                // Servicio core (DTO)
                var residentService = new ResidentService(residentRepo);
                IResidentServiceDto svcDto = residentService;

                // VM + View de Residentes
                var listVm = new ResidentListVM(svcDto);
                var listView = new ResidentListView { DataContext = listVm };

                // Swap de contenido en la misma ventana
                this.Title = $"Residentes — Sesión: {info.usuario} ({info.rol})";
                this.Content = listView;

                // Redimensionar ventana para la vista de lista
                this.MinWidth = 900;
                this.MinHeight = 600;
                this.Width = 1024;
                this.Height = 700;
                this.WindowStartupLocation = WindowStartupLocation.CenterScreen;

                // (Opcional) Control por rol:
                // if (info.rol.Equals("GUARDIA", StringComparison.OrdinalIgnoreCase)) { /* deshabilitar Add/Edit/Delete en VM */ }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar el módulo de Residentes: {ex.Message}",
                    "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void TextBox_TextChanged(object sender, TextChangedEventArgs e)
        {

        }
    }
}
