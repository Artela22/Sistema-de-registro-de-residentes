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
    // Repositorio especifico para RegistroResidente con consultas personalizadas,
    // manejo de errores y optimizacion de rendimiento.
    public class ResidentRepository : GenericRepository<RegistroResidente>, IResidentRepository
    {
        public ResidentRepository(AppDbContext context) : base(context) { }

        // Obtiene un residente por su cedula (o null si no existe).
        public async Task<RegistroResidente?> GetByCedulaAsync(string cedula)
        {
            try
            {
                var c = cedula?.Trim();
                if (string.IsNullOrWhiteSpace(c)) return null;

                return await _dbSet.AsNoTracking()
                                   .FirstOrDefaultAsync(r => r.res_Cedula == c);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Error al obtener por cedula: {ex.Message}", ex);
            }
        }

        // Verifica si existe un residente con la cedula indicada.
        public async Task<bool> ExistsCedulaAsync(string cedula)
        {
            try
            {
                var c = cedula?.Trim();
                if (string.IsNullOrWhiteSpace(c)) return false;

                return await _dbSet.AsNoTracking()
                                   .AnyAsync(r => r.res_Cedula == c);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Error al verificar cedula: {ex.Message}", ex);
            }
        }

        // Busqueda multicampo:
        // - Si solo tiene digitos/guiones: cedula exacta o prefijo.
        // - Si parece telefono (solo digitos, largo >= 7): prefijo por telefono.
        // - Caso general: prefijo por nombre/apellido, correo por contiene.
        public async Task<IEnumerable<RegistroResidente>> SearchAsync(string query)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(query))
                    return new List<RegistroResidente>();

                var q = query.Trim();
                var asNoTracking = _dbSet.AsNoTracking();

                bool looksCedula = q.All(ch => char.IsDigit(ch) || ch == '-');
                bool looksPhone = q.All(char.IsDigit) && q.Length >= 7;

                IQueryable<RegistroResidente> sql;

                if (looksCedula)
                {
                    sql = asNoTracking.Where(r =>
                        r.res_Cedula == q ||
                        r.res_Cedula.StartsWith(q));
                }
                else if (looksPhone)
                {
                    sql = asNoTracking.Where(r => r.res_Telefono.StartsWith(q));
                }
                else
                {
                    sql = asNoTracking.Where(r =>
                        r.res_Nombre.StartsWith(q) ||
                        r.res_Apellido.StartsWith(q) ||
                        EF.Functions.Like(r.res_Correo, $"%{q}%"));
                }

                return await sql
                    .OrderBy(r => r.res_Apellido)
                    .ThenBy(r => r.res_Nombre)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Error en SearchAsync: {ex.Message}", ex);
            }
        }

        public async Task<IEnumerable<RegistroResidente>> ListPagedAsync(int pageNumber, int pageSize)
        {
            try
            {
                if (pageNumber < 1 || pageSize < 1)
                    throw new ArgumentException("Los parametros de paginacion deben ser mayores que cero.");

                return await _dbSet.AsNoTracking()
                                   .OrderBy(r => r.res_Apellido)
                                   .ThenBy(r => r.res_Nombre)
                                   .ThenBy(r => r.res_Cedula) // <- asegura orden estable
                                   .Skip((pageNumber - 1) * pageSize)
                                   .Take(pageSize)
                                   .ToListAsync();
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Error al obtener pagina: {ex.Message}", ex);
            }
        }


        // Conteo total de residentes (para paginacion con total real).
        public async Task<int> CountAsync()
        {
            try
            {
                return await _dbSet.AsNoTracking().CountAsync();
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Error al contar residentes: {ex.Message}", ex);
            }
        }

        public async Task<bool> DeleteByCedulaAsync(string cedula)
        {
            try
            {
                var c = cedula?.Trim();
                if (string.IsNullOrWhiteSpace(c))
                    return false;

                // Si ya hay una instancia con la misma PK en el ChangeTracker, DETACH primero
                var local = _context.Set<RegistroResidente>()
                                    .Local
                                    .FirstOrDefault(e => e.res_Cedula == c);
                if (local != null)
                    _context.Entry(local).State = EntityState.Detached;

                // Borrado robusto por STUB (sin volver a cargar desde la BD)
                var stub = new RegistroResidente { res_Cedula = c };
                _context.Entry(stub).State = EntityState.Deleted;

                var rows = await _context.SaveChangesAsync();
                return rows > 0;
            }
            catch (DbUpdateConcurrencyException)
            {
                // No existía el registro (0 filas afectadas)
                return false;
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Error al eliminar por cedula: {ex.Message}", ex);
            }
        }

    }
}


