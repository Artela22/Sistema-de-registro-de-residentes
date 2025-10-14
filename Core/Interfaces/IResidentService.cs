using System.Collections.Generic;
using System.Threading.Tasks;
using Core.Entities;

namespace Core.Interfaces
{
    public interface IResidentService
    {
        Task<IEnumerable<RegistroResidente>> ListarAsync();
        Task<RegistroResidente> ObtenerPorCedulaAsync(string cedula);
        Task<IEnumerable<RegistroResidente>> BuscarPorApellidoAsync(string apellidoPrefix);
        Task<bool> CrearAsync(RegistroResidente residente);
        Task<bool> ActualizarAsync(RegistroResidente residente);
        Task<bool> EliminarAsync(string cedula);
    }
}
