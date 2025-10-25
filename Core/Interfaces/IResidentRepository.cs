// File: Core/Interfaces/IResidentRepository.cs
using System.Collections.Generic;
using System.Threading.Tasks;
using Core.Entities;

namespace Core.Interfaces
{
    public interface IResidentRepository : IRepository<RegistroResidente>
    {
        Task<RegistroResidente?> GetByCedulaAsync(string cedula);
        Task<bool> ExistsCedulaAsync(string cedula);

        // Busqueda multicampo: cedula (exacta o prefijo si incluye guiones/digitos),
        // nombre/apellido (prefijo), telefono (prefijo) o correo (contiene).
        Task<IEnumerable<RegistroResidente>> SearchAsync(string query);

        // Elimina por cedula usando entidad "stub" para evitar problemas de tracking.
        Task<bool> DeleteByCedulaAsync(string cedula);

        // Total de registros (util para paginacion con total real).
        Task<int> CountAsync();

        // Paginacion (ya agregada).
        Task<IEnumerable<RegistroResidente>> ListPagedAsync(int pageNumber, int pageSize);
    }
}
