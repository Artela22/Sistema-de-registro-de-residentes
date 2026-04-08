using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using Core.DTOs;
using Core.Interfaces;
using Microsoft.Win32;
using Presentation.Commands;
using Presentation.Services;
using Presentation.Views;
using System.Windows.Media.Imaging;

namespace Presentation.ViewModels
{
    public class ResidentListVM : BaseViewModel
    {
        private readonly IResidentServiceDto _svc;
        private readonly ImageStorageService _images = new();
        private readonly QrScannerService _qrScanner = new();
        private readonly QrSecurityService _qrSecurity = new();

        private BitmapImage? _previewFoto;
        public BitmapImage? PreviewFoto
        {
            get => _previewFoto;
            set { _previewFoto = value; OnPropertyChanged(); }
        }

        private BitmapImage? _previewQr;
        public BitmapImage? PreviewQr
        {
            get => _previewQr;
            set { _previewQr = value; OnPropertyChanged(); }
        }

        public ObservableCollection<ResidenteDTO> Items { get; } = new();

        private ResidenteDTO? _selectedItem;
        public ResidenteDTO? SelectedItem
        {
            get => _selectedItem;
            set
            {
                _selectedItem = value;
                OnPropertyChanged();
                ((RelayCommand)EditCommand).RaiseCanExecuteChanged();
                ((RelayCommand)DeleteCommand).RaiseCanExecuteChanged();
                _ = LoadPreviewAsync();
            }
        }

        private string _searchText = string.Empty;
        public string SearchText
        {
            get => _searchText;
            set { _searchText = value; OnPropertyChanged(); _ = BuscarAsync(); }
        }

        private string _qrScanInput = string.Empty;
        public string QrScanInput
        {
            get => _qrScanInput;
            set { _qrScanInput = value; OnPropertyChanged(); }
        }

        private string _qrValidationMessage = "Escanea un QR o carga una imagen para validar.";
        public string QrValidationMessage
        {
            get => _qrValidationMessage;
            set { _qrValidationMessage = value; OnPropertyChanged(); }
        }

        private bool _qrValidationSuccess;
        public bool QrValidationSuccess
        {
            get => _qrValidationSuccess;
            set { _qrValidationSuccess = value; OnPropertyChanged(); }
        }

        public ICommand AddCommand { get; }
        public ICommand EditCommand { get; }
        public ICommand DeleteCommand { get; }
        public ICommand BackupCommand { get; }
        public ICommand RefreshCommand { get; }
        public ICommand ValidateQrCommand { get; }
        public ICommand ScanQrImageCommand { get; }

        public ResidentListVM(IResidentServiceDto svc)
        {
            _svc = svc ?? throw new ArgumentNullException(nameof(svc));

            AddCommand = new RelayCommand(async _ => await AgregarAsync());
            EditCommand = new RelayCommand(async _ => await EditarAsync(), _ => SelectedItem != null);
            DeleteCommand = new RelayCommand(async _ => await EliminarAsync(), _ => SelectedItem != null);
            BackupCommand = new RelayCommand(_ => GenerarBackup(), _ => Items.Any());
            RefreshCommand = new RelayCommand(async _ => await CargarAsync());
            ValidateQrCommand = new RelayCommand(async _ => await ValidarQrAsync());
            ScanQrImageCommand = new RelayCommand(async _ => await EscanearImagenQrAsync());

            _ = CargarAsync();
        }

        private async Task CargarAsync()
        {
            try
            {
                Items.Clear();
                var data = await _svc.ListarAsync();
                foreach (var d in data) Items.Add(d);
                _ = LoadPreviewAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar residentes: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private async Task BuscarAsync()
        {
            try
            {
                var q = SearchText?.Trim();
                var data = string.IsNullOrWhiteSpace(q)
                    ? await _svc.ListarAsync()
                    : await _svc.BuscarAsync(q);

                Items.Clear();
                foreach (var d in data) Items.Add(d);

                if (SelectedItem != null && !Items.Any(x => x.Cedula == SelectedItem.Cedula))
                {
                    SelectedItem = Items.FirstOrDefault();
                }
                else
                {
                    _ = LoadPreviewAsync();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error en la busqueda: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private async Task AgregarAsync()
        {
            var vm = new ResidentFormVM(_svc, null);
            var view = new ResidentFormView { DataContext = vm };

            var win = new Window
            {
                Title = "Agregar residente",
                Content = view,
                Owner = Application.Current.MainWindow,
                Width = 600,
                Height = 680,
                WindowStartupLocation = WindowStartupLocation.CenterOwner
            };

            if (win.ShowDialog() == true)
                await CargarAsync();
        }

        private async Task EditarAsync()
        {
            if (SelectedItem is null) return;

            var vm = new ResidentFormVM(_svc, SelectedItem);
            var view = new ResidentFormView { DataContext = vm };

            var win = new Window
            {
                Title = "Editar residente",
                Content = view,
                Owner = Application.Current.MainWindow,
                Width = 600,
                Height = 680,
                WindowStartupLocation = WindowStartupLocation.CenterOwner
            };

            if (win.ShowDialog() == true)
                await CargarAsync();
        }

        private async Task EliminarAsync()
        {
            if (SelectedItem is null) return;

            var r = MessageBox.Show($"¿Eliminar a {SelectedItem.Nombre} {SelectedItem.Apellido}?",
                                    "Confirmar", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (r != MessageBoxResult.Yes) return;

            var (ok, msg) = await _svc.EliminarAsync(SelectedItem.Cedula);
            if (!ok)
            {
                MessageBox.Show(msg ?? "No se pudo eliminar", "Aviso", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            await CargarAsync();
        }

        private void GenerarBackup()
        {
            MessageBox.Show("Funcion de Backup Excel se implementara en el modulo EXPORTS.", "Info",
                MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private async Task LoadPreviewAsync()
        {
            try
            {
                PreviewFoto = null;
                PreviewQr = null;

                var sel = SelectedItem;
                if (sel == null) return;

                var dto = await _svc.ObtenerPorCedulaAsync(sel.Cedula);
                if (dto == null) return;

                PreviewFoto = _images.LoadBitmapNoLock(dto.FotoPath);
                PreviewQr = _images.LoadBitmapNoLock(dto.QrCodePath);
            }
            catch
            {
                // Silencioso: deja preview en null si falla
            }
        }

        private async Task EscanearImagenQrAsync()
        {
            try
            {
                var ofd = new OpenFileDialog
                {
                    Filter = "Imagenes|*.png;*.jpg;*.jpeg;*.bmp;*.webp",
                    Title = "Seleccionar imagen con codigo QR"
                };

                if (ofd.ShowDialog() != true) return;

                var qrText = _qrScanner.DecodeFromImage(ofd.FileName);
                if (string.IsNullOrWhiteSpace(qrText))
                {
                    QrValidationSuccess = false;
                    QrValidationMessage = "No se detecto un codigo QR valido en la imagen.";
                    return;
                }

                QrScanInput = qrText.Trim();
                await ValidarQrAsync();
            }
            catch (Exception ex)
            {
                QrValidationSuccess = false;
                QrValidationMessage = "No se pudo escanear la imagen.";
            }
        }

        private async Task ValidarQrAsync()
        {
            var raw = QrScanInput?.Trim() ?? string.Empty;
            if (string.IsNullOrWhiteSpace(raw))
            {
                QrValidationSuccess = false;
                QrValidationMessage = "Debes escanear o pegar un contenido QR.";
                return;
            }

            if (raw.Length > 600)
            {
                QrValidationSuccess = false;
                QrValidationMessage = "Contenido QR demasiado largo.";
                return;
            }

            if (!_qrSecurity.TryValidatePayload(raw, out var cedula, out var payloadError))
            {
                QrValidationSuccess = false;
                QrValidationMessage = $"QR invalido: {payloadError}";
                return;
            }

            var residente = await _svc.ObtenerPorCedulaAsync(cedula);
            if (residente == null)
            {
                QrValidationSuccess = false;
                QrValidationMessage = $"QR valido pero no existe residente con cedula {cedula}.";
                return;
            }

            QrValidationSuccess = true;
            QrValidationMessage = $"Residente valido: {residente.Nombre} {residente.Apellido} ({residente.Cedula}).";

            var enLista = Items.FirstOrDefault(x => x.Cedula == residente.Cedula);
            if (enLista == null)
            {
                Items.Insert(0, residente);
                enLista = residente;
            }

            SelectedItem = enLista;
        }
    }
}
