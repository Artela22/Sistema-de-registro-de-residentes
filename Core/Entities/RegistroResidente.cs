using System;
using System.ComponentModel.DataAnnotations;

namespace Core.Entities
{
    /// <summary>
    /// Representa un residente registrado en la base de datos municipal.
    /// </summary>
    public class RegistroResidente
    {
        [Key] // La cédula será la clave primaria
        [Required]
        [MaxLength(20)]
        public string res_Cedula { get; set; }

        [Required]
        [MaxLength(50)]
        public string res_Nombre { get; set; }

        [Required]
        [MaxLength(50)]
        public string res_Apellido { get; set; }

        [MaxLength(150)]
        public string res_Direccion { get; set; }

        [MaxLength(20)]
        public string res_Telefono { get; set; }

        [EmailAddress]
        [MaxLength(80)]
        public string res_Correo { get; set; }

        [MaxLength(200)]
        public string res_Observaciones { get; set; }

        public DateTime res_FechaRegistro { get; set; } = DateTime.Now;
    }
}
