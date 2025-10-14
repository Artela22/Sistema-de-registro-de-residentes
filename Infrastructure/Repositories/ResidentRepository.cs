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
    /// Repositorio específico para RegistroResidente con consultas personalizadas,
    /// manejo de errores y optimización de rendimiento.
    /// </summary>
    public class ResidentRepository : GenericRepository<RegistroResidente>, IResidentRepository
    {
        public ResidentRepository(AppDbContext context) : base(context) { }

        /// <summary>
        /// Obtiene un residente por su cédula.
        /// </summary>
        public async Task<RegistroResidente> GetByCedulaAsync(string cedula)
        {
            try
            {
                return await _dbSet.AsNoTracking()
                                   .FirstOrDefaultAsync(r => r.res_Cedula == cedula);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Error al obtener residente por cédula: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Verifica si existe una cédula registrada.
        /// </summary>
        public async Task<bool> ExistsCedulaAsync(string cedula)
        {
            try
            {
                return await _dbSet.AsNoTracking()
                                   .AnyAsync(r => r.res_Cedula == cedula);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Error al verificar existencia de cédula: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Busca residentes por apellido (prefijo).
        /// Cumple con la interfaz IResidentRepository.
        /// </summary>
        public async Task<IEnumerable<RegistroResidente>> SearchByApellidoAsync(string apellidoStartsWith)
        {
            return await SearchByApellidoInternalAsync(apellidoStartsWith, false);
        }

        /// <summary>
        /// Método extendido interno que permite buscar por coincidencia parcial o prefijo.
        /// </summary>
        private async Task<IEnumerable<RegistroResidente>> SearchByApellidoInternalAsync(string apellido, bool contiene)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(apellido))
                    return new List<RegistroResidente>();

                var filtro = apellido.Trim();
                IQueryable<RegistroResidente> query = _dbSet.AsNoTracking();

                query = contiene
                    ? query.Where(r => EF.Functions.Like(r.res_Apellido, $"%{filtro}%"))
                    : query.Where(r => r.res_Apellido.StartsWith(filtro));

                return await query.OrderBy(r => r.res_Apellido)
                                  .ThenBy(r => r.res_Nombre)
                                  .ToListAsync();
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Error al buscar residentes: {ex.Message}", ex);
            }
        }


        /// <summary>
        /// Devuelve una lista paginada de residentes, ideal para interfaces con gran cantidad de datos.
        /// </summary>
        public async Task<IEnumerable<RegistroResidente>> ListPagedAsync(int pageNumber, int pageSize)
        {
            try
            {
                if (pageNumber < 1 || pageSize < 1)
                    throw new ArgumentException("Los parámetros de paginación deben ser mayores que cero.");

                return await _dbSet.AsNoTracking()
                                   .OrderBy(r => r.res_Apellido)
                                   .ThenBy(r => r.res_Nombre)
                                   .Skip((pageNumber - 1) * pageSize)
                                   .Take(pageSize)
                                   .ToListAsync();
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Error al obtener la lista paginada: {ex.Message}", ex);
            }
        }
    }
}

