
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Core.Entities;
using Core.Interfaces;
using Infrastructure.Data;

namespace Infrastructure.Repositories
{
    /// <summary>
    /// Repositorio específico para ControlUsuario con consultas personalizadas.
    /// Opción B: nunca retorna null en métodos no-nullable; lanza excepción si no encuentra.
    /// </summary>
    public class UserRepository : GenericRepository<ControlUsuario>, IUserRepository
    {
        public UserRepository(AppDbContext context) : base(context) { }

        public async Task<ControlUsuario> GetByIdIntAsync(int id)
        {
            var u = await _dbSet.AsNoTracking()
                                .FirstOrDefaultAsync(x => x.usr_Id == id);

            return u ?? throw new InvalidOperationException(
                $"No se encontró usuario con Id '{id}'.");
        }

        public async Task<ControlUsuario> GetByNombreCuentaAsync(string nombreCuenta)
        {
            if (string.IsNullOrWhiteSpace(nombreCuenta))
                throw new ArgumentException("El nombre de cuenta es obligatorio.", nameof(nombreCuenta));

            var n = nombreCuenta.Trim();

            var u = await _dbSet.AsNoTracking()
                                .FirstOrDefaultAsync(x => x.usr_NombreCuenta == n);

            return u ?? throw new InvalidOperationException(
                $"No se encontró usuario con nombre de cuenta '{n}'.");
        }

        public async Task<bool> ExistsNombreCuentaAsync(string nombreCuenta)
        {
            if (string.IsNullOrWhiteSpace(nombreCuenta)) return false;

            var n = nombreCuenta.Trim();

            return await _dbSet.AsNoTracking()
                               .AnyAsync(x => x.usr_NombreCuenta == n);
        }

        public async Task<IEnumerable<ControlUsuario>> GetByRolAsync(string rol)
        {
            if (string.IsNullOrWhiteSpace(rol)) return new List<ControlUsuario>();

            var r = rol.Trim();

            return await _dbSet.AsNoTracking()
                               .Where(x => x.usr_Rol == r)
                               .OrderBy(x => x.usr_NombreCuenta)
                               .ToListAsync();
        }

        public async Task<IEnumerable<ControlUsuario>> SearchByNombreAsync(string nombreStartsWith)
        {
            if (string.IsNullOrWhiteSpace(nombreStartsWith)) return new List<ControlUsuario>();

            var prefix = nombreStartsWith.Trim();

            return await _dbSet.AsNoTracking()
                               .Where(x => x.usr_NombreCuenta.StartsWith(prefix))
                               .OrderBy(x => x.usr_NombreCuenta)
                               .ToListAsync();
        }
    }
}
