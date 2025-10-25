// File: Core/DTOs/ResidenteDTO.cs
using System;

namespace Core.DTOs
{
    public class ResidenteDTO
    {
        public string Cedula { get; set; } = string.Empty;
        public string Nombre { get; set; } = string.Empty;
        public string Apellido { get; set; } = string.Empty;
        public string Direccion { get; set; } = string.Empty;
        public string Telefono { get; set; } = string.Empty;
        public string Correo { get; set; } = string.Empty;
        public string Observaciones { get; set; } = string.Empty;

        public DateTime FechaRegistro { get; set; } = DateTime.Now;

        public DateTime res_FechaUltimaEdicion { get; set; } = DateTime.Now;


        // UI payload opcional (no EF)
        public byte[]? Foto { get; set; }

        // Rutas persistidas en BD
        public string? FotoPath { get; set; }
        public string? QrCodePath { get; set; }
    }
}
