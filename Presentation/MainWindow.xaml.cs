using System;
using System.Windows;
using System.Windows.Controls; // PasswordBox
using Core.Services;
using Infrastructure.Data;
using Infrastructure.Repositories;
using Presentation.ViewModels;

namespace Presentation
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            // Wiring mínimo
            var factory = new AppDbContextFactory();
            var ctx = factory.CreateDbContext(Array.Empty<string>());
            var userRepo = new UserRepository(ctx);
            var auth = new AuthService(userRepo);

            var vm = new LoginViewModel(auth);
            vm.LoginExitoso += (_, info) =>
            {
                MessageBox.Show($"Login OK: {info.usuario} ({info.rol})");
                // TODO: navegar a ventana principal
            };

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
    }
}
