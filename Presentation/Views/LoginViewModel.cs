using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using Core.Interfaces;
using Presentation.Commands;

namespace Presentation.ViewModels
{
    public class LoginViewModel : INotifyPropertyChanged
    {
        private readonly IAuthService _auth;

        private string _usuario = string.Empty;
        private string _password = string.Empty;
        private string _mensaje = string.Empty;
        private bool _isBusy;

        public string Usuario
        {
            get => _usuario;
            set { _usuario = value; OnPropertyChanged(); ((RelayCommand)IniciarSesionCommand).RaiseCanExecuteChanged(); }
        }

        public string Password
        {
            get => _password;
            set { _password = value; OnPropertyChanged(); ((RelayCommand)IniciarSesionCommand).RaiseCanExecuteChanged(); }
        }

        public string Mensaje
        {
            get => _mensaje;
            set { _mensaje = value; OnPropertyChanged(); }
        }

        public bool IsBusy
        {
            get => _isBusy;
            set { _isBusy = value; OnPropertyChanged(); ((RelayCommand)IniciarSesionCommand).RaiseCanExecuteChanged(); }
        }

        public ICommand IniciarSesionCommand { get; }

        public event EventHandler<(string usuario, string rol)>? LoginExitoso;
        public event PropertyChangedEventHandler? PropertyChanged;

        public LoginViewModel(IAuthService auth)
        {
            _auth = auth ?? throw new ArgumentNullException(nameof(auth));
            IniciarSesionCommand = new RelayCommand(async _ => await IniciarSesionAsync(), _ => PuedeIniciar());
        }

        private bool PuedeIniciar()
            => !IsBusy && !string.IsNullOrWhiteSpace(Usuario) && !string.IsNullOrWhiteSpace(Password);

        private async Task IniciarSesionAsync()
        {
            IsBusy = true;
            Mensaje = string.Empty;

            try
            {
                var (ok, user, err) = await _auth.LoginAsync(Usuario, Password);
                if (!ok || user is null)
                {
                    Mensaje = err ?? "Credenciales inválidas.";
                    return;
                }

                Mensaje = $"Bienvenido {user.usr_NombreCuenta}";
                LoginExitoso?.Invoke(this, (user.usr_NombreCuenta, user.usr_Rol));
            }
            catch (Exception ex)
            {
                Mensaje = $"Error de login: {ex.Message}";
#if DEBUG
                MessageBox.Show(Mensaje, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
#endif
            }
            finally
            {
                IsBusy = false;
            }
        }

        private void OnPropertyChanged([CallerMemberName] string? name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
