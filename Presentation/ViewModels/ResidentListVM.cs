using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using Core.DTOs;
using Core.Interfaces;
using Presentation.Commands;
using Presentation.Views;
using System.Windows.Media.Imaging;
using Presentation.Services;


namespace Presentation.ViewModels
{
    public class ResidentListVM : BaseViewModel
    {
        private readonly IResidentServiceDto _svc;

        private readonly ImageStorageService _images = new();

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

                _ = LoadPreviewAsync(); // NUEVO: carga foto/QR al cambiar seleccion
            }

        }

        private string _searchText = string.Empty;
        public string SearchText
        {
            get => _searchText;
            set { _searchText = value; OnPropertyChanged(); _ = BuscarAsync(); }
        }

        public ICommand AddCommand { get; }
        public ICommand EditCommand { get; }
        public ICommand DeleteCommand { get; }
        public ICommand BackupCommand { get; }
        public ICommand RefreshCommand { get; }

        public ResidentListVM(IResidentServiceDto svc)
        {
            _svc = svc ?? throw new ArgumentNullException(nameof(svc));

            AddCommand = new RelayCommand(async _ => await AgregarAsync());
            EditCommand = new RelayCommand(async _ => await EditarAsync(), _ => SelectedItem != null);
            DeleteCommand = new RelayCommand(async _ => await EliminarAsync(), _ => SelectedItem != null);
            BackupCommand = new RelayCommand(_ => GenerarBackup(), _ => Items.Any());
            RefreshCommand = new RelayCommand(async _ => await CargarAsync());

            _ = CargarAsync();
        }

        private async Task CargarAsync()
        {
            try
            {
                Items.Clear();
                var data = await _svc.ListarAsync();
                foreach (var d in data) Items.Add(d);

                // NUEVO: recarga preview de seleccionado actual (si aplica)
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
                IEnumerable<ResidenteDTO> data;

                if (string.IsNullOrWhiteSpace(q))
                {
                    data = await _svc.ListarAsync();
                }
                else
                {
                    // NUEVO: busqueda unificada (cedula, nombre, apellido, telefono, correo)
                    data = await _svc.BuscarAsync(q);
                }

                Items.Clear();
                foreach (var d in data) Items.Add(d);

                // Refresca preview si el seleccionado ya no está en la lista
                if (SelectedItem != null && !Items.Any(x => x.Cedula == SelectedItem.Cedula))
                {
                    SelectedItem = Items.FirstOrDefault();
                }
                else
                {
                    // Aun cuando siga seleccionado, recarga preview por si rutas cambiaron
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
            // Placeholder para módulo EXPORTS (Día 5–6)
            MessageBox.Show("Función de Backup Excel se implementará en el módulo EXPORTS.", "Info",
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

                // Re-consulta para asegurar que FotoPath/QrCodePath esten actualizados
                var dto = await _svc.ObtenerPorCedulaAsync(sel.Cedula);
                if (dto == null) return;

                PreviewFoto = _images.LoadBitmapNoLock(dto.FotoPath);
                PreviewQr = _images.LoadBitmapNoLock(dto.QrCodePath);
            }
            catch
            {
                // no lanzar excepcion a UI; deja preview en null si falla
            }
        }

    }
}
