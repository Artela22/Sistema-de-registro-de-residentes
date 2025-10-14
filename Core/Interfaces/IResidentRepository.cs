using System.Collections.Generic;
using System.Threading.Tasks;
using Core.Entities;

namespace Core.Interfaces
{
    public interface IResidentRepository : IRepository<RegistroResidente>
    {
        Task<RegistroResidente> GetByCedulaAsync(string cedula);
        Task<bool> ExistsCedulaAsync(string cedula);
        Task<IEnumerable<RegistroResidente>> SearchByApellidoAsync(string apellidoStartsWith);
    }
}
