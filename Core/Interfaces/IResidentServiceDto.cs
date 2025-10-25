// File: Core/Interfaces/IResidentServiceDto.cs
using System.Collections.Generic;
using System.Threading.Tasks;
using Core.DTOs;
using Core.Entities;

namespace Core.Interfaces
{
    /// <summary>
    /// Contratos de servicio orientados a DTO para el módulo de Residentes.
    /// No reemplaza a IResidentService existente; coexiste para migración limpia.
    /// </summary>
    public interface IResidentServiceDto
    {
        Task<IEnumerable<ResidenteDTO>> ListarAsync();
        Task<(IEnumerable<ResidenteDTO> data, int total)> ListarPaginadoAsync(int pageNumber, int pageSize);

        Task<ResidenteDTO?> ObtenerPorCedulaAsync(string cedula);
        //Task<IEnumerable<ResidenteDTO>> BuscarPorApellidoAsync(string apellidoPrefix);
        Task<IEnumerable<ResidenteDTO>> BuscarAsync(string query);

        Task<(bool ok, string? mensaje)> CrearAsync(ResidenteDTO dto);
        Task<(bool ok, string? mensaje)> ActualizarAsync(ResidenteDTO dto);
        Task<(bool ok, string? mensaje)> EliminarAsync(string cedula);
       // Task<IEnumerable<RegistroResidente>> BuscarPorApellidoAsync(string apellidoPrefix);
    }
}
