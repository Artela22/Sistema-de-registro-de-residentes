using System.Collections.Generic;
using System.Threading.Tasks;
using Core.Entities;

namespace Core.Interfaces
{
    public interface IUserRepository : IRepository<ControlUsuario>
    {
        Task<ControlUsuario> GetByIdIntAsync(int id);
        Task<ControlUsuario> GetByNombreCuentaAsync(string nombreCuenta);
        Task<bool> ExistsNombreCuentaAsync(string nombreCuenta);
        Task<IEnumerable<ControlUsuario>> GetByRolAsync(string rol);
        Task<IEnumerable<ControlUsuario>> SearchByNombreAsync(string nombreStartsWith);
    }
}
