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
    /// Repositorio específico para RegistroResidente con consultas personalizadas.
    /// </summary>
    public class ResidentRepository : GenericRepository<RegistroResidente>, IResidentRepository
    {
        public ResidentRepository(AppDbContext context) : base(context) { }

        public async Task<RegistroResidente> GetByCedulaAsync(string cedula)
        {
            return await _dbSet.AsNoTracking()
                               .FirstOrDefaultAsync(r => r.res_Cedula == cedula);
        }

        public async Task<bool> ExistsCedulaAsync(string cedula)
        {
            return await _dbSet.AsNoTracking()
                               .AnyAsync(r => r.res_Cedula == cedula);
        }

        public async Task<IEnumerable<RegistroResidente>> SearchByApellidoAsync(string apellidoStartsWith)
        {
            if (string.IsNullOrWhiteSpace(apellidoStartsWith))
                return new List<RegistroResidente>();

            var prefix = apellidoStartsWith.Trim();
            return await _dbSet.AsNoTracking()
                               .Where(r => r.res_Apellido.StartsWith(prefix))
                               .OrderBy(r => r.res_Apellido)
                               .ThenBy(r => r.res_Nombre)
                               .ToListAsync();
        }
    }
}
