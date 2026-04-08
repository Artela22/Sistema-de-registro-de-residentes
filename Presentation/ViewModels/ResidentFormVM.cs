using System;
using System.IO;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media.Imaging;
using Core.DTOs;
using Core.Interfaces;
using Microsoft.Win32;
using Presentation.Commands;
using Presentation.Services;

namespace Presentation.ViewModels
{
    public class ResidentFormVM : BaseViewModel
    {
        private readonly IResidentServiceDto _svc;
        private readonly bool _isEdit;

        // New: local services for photo and QR storage
        private readonly ImageStorageService _images = new();
        private readonly QrStorageService _qr = new();
        private readonly QrSecurityService _qrSecurity = new();

        // New: in-memory photo bytes selected by the user (not sent to Core)
        private byte[]? _newPhotoBytes;

        public string Titulo => _isEdit ? "Editar residente" : "Agregar residente";

        private ResidenteDTO _item = new();
        public ResidenteDTO Item
        {
            get => _item;
            set { _item = value; OnPropertyChanged(); }
        }

        private string _mensaje = string.Empty;
        public string Mensaje
        {
            get => _mensaje;
            set { _mensaje = value; OnPropertyChanged(); }
        }

        private BitmapImage? _fotoPreview;
        public BitmapImage? FotoPreview
        {
            get => _fotoPreview;
            set { _fotoPreview = value; OnPropertyChanged(); }
        }

        // Optional: allow forcing QR regeneration on edit
        private bool _regenerarQr;
        public bool RegenerarQr
        {
            get => _regenerarQr;
            set { _regenerarQr = value; OnPropertyChanged(); }
        }

        public ICommand SaveCommand { get; }
        public ICommand CancelCommand { get; }
        public ICommand UploadPhotoCommand { get; }

        public ResidentFormVM(IResidentServiceDto svc, ResidenteDTO? toEdit)
        {
            _svc = svc ?? throw new ArgumentNullException(nameof(svc));
            _isEdit = toEdit != null;

            // Map incoming DTO (include paths)
            Item = toEdit != null
                ? new ResidenteDTO
                {
                    Cedula = toEdit.Cedula,
                    Nombre = toEdit.Nombre,
                    Apellido = toEdit.Apellido,
                    Direccion = toEdit.Direccion,
                    Telefono = toEdit.Telefono,
                    Correo = toEdit.Correo,
                    Observaciones = toEdit.Observaciones,
                    FechaRegistro = toEdit.FechaRegistro,
                    FotoPath = toEdit.FotoPath,
                    QrCodePath = toEdit.QrCodePath
                }
                : new ResidenteDTO();

            // If there is an existing photo on disk, show it
            if (!string.IsNullOrWhiteSpace(Item.FotoPath))
                FotoPreview = _images.LoadBitmapNoLock(Item.FotoPath);

            // On create -> generate QR by default; on edit -> let user decide
            RegenerarQr = !_isEdit;

            SaveCommand = new RelayCommand(async _ => await GuardarAsync());
            CancelCommand = new RelayCommand(_ => CerrarVentana(false));
            UploadPhotoCommand = new RelayCommand(_ => SubirFoto());
        }

        private void SubirFoto()
        {
            var ofd = new OpenFileDialog
            {
                Filter = "Imagenes|*.png;*.jpg;*.jpeg;*.webp;*.bmp",
                Title = "Seleccionar foto"
            };
            if (ofd.ShowDialog() == true)
            {
                var bytes = File.ReadAllBytes(ofd.FileName);
                _newPhotoBytes = bytes; // keep in memory until save
                FotoPreview = LoadPreview(bytes);
            }
        }

        private static BitmapImage LoadPreview(byte[] bytes)
        {
            var img = new BitmapImage();
            using var ms = new MemoryStream(bytes);
            img.BeginInit();
            img.CacheOption = BitmapCacheOption.OnLoad;
            img.StreamSource = ms;
            img.EndInit();
            img.Freeze();
            return img;
        }

        private async Task GuardarAsync()
        {
            try
            {
                Mensaje = string.Empty;

                // 1) Save/replace photo on disk and set FotoPath (Core only stores the path)
                if (_newPhotoBytes != null && _newPhotoBytes.Length > 0)
                {
                    Item.FotoPath = _images.SaveOrReplace(Item.Cedula, _newPhotoBytes, Item.FotoPath);
                }

                // 2) Generate QR if requested or missing
                if (RegenerarQr || string.IsNullOrWhiteSpace(Item.QrCodePath))
                {
                    if (!string.IsNullOrWhiteSpace(Item.QrCodePath))
                        _qr.DeleteIfExists(Item.QrCodePath); // optional cleanup

                    var payload = _qrSecurity.CreateSignedPayload(Item.Cedula);
                    Item.QrCodePath = _qr.GenerateAndSave(Item.Cedula, payload);
                }

                // 3) Persist via Core service (DTO carries only paths, not bytes)
                var result = _isEdit
                    ? await _svc.ActualizarAsync(Item)
                    : await _svc.CrearAsync(Item);

                if (!result.ok)
                {
                    Mensaje = result.mensaje ?? "Operacion no realizada.";
                    return;
                }

                // optional: clear in-memory bytes after success
                _newPhotoBytes = null;

                CerrarVentana(true);
            }
            catch (Exception ex)
            {
                Mensaje = ex.Message;
            }
        }

        private void CerrarVentana(bool dialogResult)
        {
            foreach (Window w in Application.Current.Windows)
            {
                if (w.Content == null) continue;
                if (w.Content == this || (w.Content as FrameworkElement)?.DataContext == this)
                {
                    w.DialogResult = dialogResult;
                    w.Close();
                    break;
                }
            }
        }
    }
}
