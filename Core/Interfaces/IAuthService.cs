using System.Threading.Tasks;
using Core.Entities;

namespace Core.Interfaces
{
	/// <summary>
	/// Contrato para autenticación y gestión básica de usuarios.
	/// </summary>
	public interface IAuthService
	{
		/// <summary>
		/// Valida credenciales y retorna el usuario si son correctas.
		/// </summary>
		Task<(bool Ok, ControlUsuario? Usuario, string? Error)> LoginAsync(string nombreCuenta, string password);

		/// <summary>
		/// Crea un usuario nuevo con hash de contraseña. Retorna false si ya existe el nombre.
		/// </summary>
		Task<bool> CrearUsuarioAsync(string nombreCuenta, string password, string rol, bool activo = true);

		/// <summary>
		/// Cambia la contraseña del usuario.
		/// </summary>
		Task<bool> CambiarPasswordAsync(int userId, string passwordNueva);

		/// <summary>
		/// Activa/Desactiva un usuario.
		/// </summary>
		Task<bool> SetActivoAsync(int userId, bool activo);
	}
}
