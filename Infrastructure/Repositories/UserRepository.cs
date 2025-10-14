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
    /// </summary>
    public class UserRepository : GenericRepository<ControlUsuario>, IUserRepository
    {
        public UserRepository(AppDbContext context) : base(context) { }

        public async Task<ControlUsuario> GetByIdIntAsync(int id)
        {
            return await _dbSet.AsNoTracking()
                               .FirstOrDefaultAsync(u => u.usr_Id == id);
        }

        public async Task<ControlUsuario> GetByNombreCuentaAsync(string nombreCuenta)
        {
            if (string.IsNullOrWhiteSpace(nombreCuenta)) return null;

            var n = nombreCuenta.Trim();
            return await _dbSet.AsNoTracking()
                               .FirstOrDefaultAsync(u => u.usr_NombreCuenta == n);
        }

        public async Task<bool> ExistsNombreCuentaAsync(string nombreCuenta)
        {
            if (string.IsNullOrWhiteSpace(nombreCuenta)) return false;

            var n = nombreCuenta.Trim();
            return await _dbSet.AsNoTracking()
                               .AnyAsync(u => u.usr_NombreCuenta == n);
        }

        public async Task<IEnumerable<ControlUsuario>> GetByRolAsync(string rol)
        {
            if (string.IsNullOrWhiteSpace(rol)) return new List<ControlUsuario>();

            var r = rol.Trim();
            return await _dbSet.AsNoTracking()
                               .Where(u => u.usr_Rol == r)
                               .OrderBy(u => u.usr_NombreCuenta)
                               .ToListAsync();
        }

        public async Task<IEnumerable<ControlUsuario>> SearchByNombreAsync(string nombreStartsWith)
        {
            if (string.IsNullOrWhiteSpace(nombreStartsWith)) return new List<ControlUsuario>();

            var prefix = nombreStartsWith.Trim();
            return await _dbSet.AsNoTracking()
                               .Where(u => u.usr_NombreCuenta.StartsWith(prefix))
                               .OrderBy(u => u.usr_NombreCuenta)
                               .ToListAsync();
        }
    }
}
