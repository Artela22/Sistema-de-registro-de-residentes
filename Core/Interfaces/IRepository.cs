using System.Collections.Generic;
using System.Threading.Tasks;

namespace Core.Interfaces
{
    /// <summary>
    /// Define las operaciones básicas de un repositorio genérico.
    /// </summary>
    /// <typeparam name="T">Entidad del dominio (por ejemplo, Residente o Usuario).</typeparam>
    public interface IRepository<T> where T : class
    {
        /// <summary>
        /// Obtiene todos los registros de la entidad.
        /// </summary>
        Task<IEnumerable<T>> GetAllAsync();

        /// <summary>
        /// Obtiene un registro por su identificador.
        /// </summary>
        Task<T> GetByIdAsync(object id);

        /// <summary>
        /// Agrega un nuevo registro a la base de datos.
        /// </summary>
        Task AddAsync(T entity);

        /// <summary>
        /// Actualiza un registro existente.
        /// </summary>
        void Update(T entity);

        /// <summary>
        /// Elimina un registro existente.
        /// </summary>
        void Delete(T entity);

        /// <summary>
        /// Guarda los cambios pendientes en la base de datos.
        /// </summary>
        Task<int> SaveChangesAsync();
    }
}
