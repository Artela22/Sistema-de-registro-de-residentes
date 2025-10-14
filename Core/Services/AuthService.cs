using System;
using System.Threading.Tasks;
using Core.Entities;
using Core.Helpers;
using Core.Interfaces;

namespace Core.Services
{
    /// <summary>
    /// Servicio de autenticación y gestión básica de usuarios.
    /// </summary>
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _users;

        public AuthService(IUserRepository users)
        {
            _users = users ?? throw new ArgumentNullException(nameof(users));
        }

        public async Task<(bool Ok, ControlUsuario? Usuario, string? Error)> LoginAsync(string nombreCuenta, string password)
        {
            try
            {
                var user = await _users.GetByNombreCuentaAsync(Normalize(nombreCuenta));
                if (user is null) return (false, null, "Usuario no encontrado.");
                if (!user.usr_Activo) return (false, null, "Usuario inactivo.");
                if (!PasswordHelper.VerifyPassword(password, user.usr_ClaveHash))
                    return (false, null, "Credenciales inválidas.");
                return (true, user, null);
            }
            catch (Exception ex)
            {
                return (false, null, $"Error de autenticación: {ex.Message}");
            }
        }

        public async Task<bool> CrearUsuarioAsync(string nombreCuenta, string password, string rol, bool activo = true)
        {
            try
            {
                var cuenta = Normalize(nombreCuenta);
                if (await _users.ExistsNombreCuentaAsync(cuenta))
                    return false;

                var entidad = new ControlUsuario
                {
                    usr_NombreCuenta = cuenta,
                    usr_ClaveHash = PasswordHelper.HashPassword(password),
                    usr_Rol = Normalize(rol),
                    usr_Activo = activo
                };

                await _users.AddAsync(entidad);
                await _users.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> CambiarPasswordAsync(int userId, string passwordNueva)
        {
            try
            {
                var user = await _users.GetByIdIntAsync(userId);
                if (user is null) return false;

                user.usr_ClaveHash = PasswordHelper.HashPassword(passwordNueva);
                _users.Update(user);
                await _users.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> SetActivoAsync(int userId, bool activo)
        {
            try
            {
                var user = await _users.GetByIdIntAsync(userId);
                if (user is null) return false;

                user.usr_Activo = activo;
                _users.Update(user);
                await _users.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        private static string Normalize(string? s) => (s ?? string.Empty).Trim();
    }
}
