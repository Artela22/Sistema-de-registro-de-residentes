// File: Core/Entities/RegistroResidente.cs
using System;
using System.ComponentModel.DataAnnotations;

namespace Core.Entities
{
    public class RegistroResidente
    {
        [Key]
        [Required]
        [MaxLength(20)]
        public string res_Cedula { get; set; } = string.Empty;

        [Required]
        [MaxLength(50)]
        public string res_Nombre { get; set; } = string.Empty;

        [Required]
        [MaxLength(50)]
        public string res_Apellido { get; set; } = string.Empty;

        [MaxLength(150)]
        public string res_Direccion { get; set; } = string.Empty;

        [MaxLength(20)]
        public string res_Telefono { get; set; } = string.Empty;

        [EmailAddress]
        [MaxLength(80)]
        public string res_Correo { get; set; } = string.Empty;

        [MaxLength(600)]
        public string res_Observaciones { get; set; } = string.Empty;

        public DateTime res_FechaRegistro { get; set; } = DateTime.Now;

        // Nueva: fecha/hora de última edición (no visible en UI)
        public DateTime res_FechaUltimaEdicion { get; set; } = DateTime.Now;

        [MaxLength(260)]
        public string? res_FotoPath { get; set; }

        [MaxLength(260)]
        public string? res_QrPath { get; set; }
    }
}
