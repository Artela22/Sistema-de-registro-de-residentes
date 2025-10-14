using System.ComponentModel.DataAnnotations;

namespace Core.Entities
{
    /// <summary>
    /// Representa a un usuario autorizado del sistema.
    /// Controla acceso, roles y estado de actividad.
    /// </summary>
    public class ControlUsuario
    {
        [Key] // Clave primaria del usuario
        public int usr_Id { get; set; }

        [Required]
        [MaxLength(50)]
        public string usr_NombreCuenta { get; set; }

        [Required]
        public string usr_ClaveHash { get; set; }

        [Required]
        [MaxLength(20)]
        public string usr_Rol { get; set; }

        public bool usr_Activo { get; set; } = true;
    }
}
