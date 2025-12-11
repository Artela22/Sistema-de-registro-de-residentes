using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Core.DTOs;
using Core.Entities;
using Core.Helpers;
using Core.Interfaces;

namespace Core.Services
{
    /// <summary>
    /// Lógica de negocio para gestión de residentes.
    /// API por ENTIDADES (IResidentService) + API por DTO (IResidentServiceDto - explícita).
    /// </summary>
    public class ResidentService : IResidentService, IResidentServiceDto
    {
        private readonly IResidentRepository _repo;
        private readonly ValidationHelper _validator;

        // Wrapper IResidentService (bool) → delega en la ruta DTO (tupla)
        async Task<bool> IResidentService.EliminarAsync(string cedula)
        {
            var (ok, _) = await ((IResidentServiceDto)this).EliminarAsync(cedula);
            return ok;
        }

        public ResidentService(IResidentRepository repo)
        {
            _repo = repo ?? throw new ArgumentNullException(nameof(repo));
            _validator = new ValidationHelper();
        }

        // =========================================================
        //  API por ENTIDAD — IResidentService
        // =========================================================

        public async Task<IEnumerable<RegistroResidente>> ListarAsync()
            => await _repo.GetAllAsync();

        public async Task<RegistroResidente> ObtenerPorCedulaAsync(string cedula)
        {
            var norm = NormalizeCedula(cedula);
            var e = await _repo.GetByCedulaAsync(norm);
            if (e is null) throw new KeyNotFoundException($"No existe un residente con cédula {norm}.");
            return e;
        }

        public async Task<IEnumerable<RegistroResidente>> BuscarPorApellidoAsync(string apellidoPrefix)
        {
            var ap = _validator?.NormalizarTexto(apellidoPrefix ?? string.Empty)
                     ?? (apellidoPrefix ?? string.Empty).Trim();

            if (string.IsNullOrWhiteSpace(ap))
                return Enumerable.Empty<RegistroResidente>();

            var lista = await _repo.SearchAsync(ap);
            return lista.Where(r => r.res_Apellido.StartsWith(ap));
        }

        public async Task<bool> CrearAsync(RegistroResidente residente)
        {
            ValidarCamposObligatorios(residente);

            var ced = NormalizeCedula(residente.res_Cedula);
            if (await _repo.ExistsCedulaAsync(ced)) return false;

            residente.res_Cedula = ced;
            if (residente.res_FechaRegistro == default) residente.res_FechaRegistro = DateTime.Now;
            residente.res_FechaUltimaEdicion = DateTime.Now;

            await _repo.AddAsync(residente);
            await _repo.SaveChangesAsync();
            return true;
        }

        public async Task<bool> ActualizarAsync(RegistroResidente residente)
        {
            ValidarCamposObligatorios(residente);

            var ced = NormalizeCedula(residente.res_Cedula);
            var actual = await _repo.GetByCedulaAsync(ced);
            if (actual is null) return false;

            actual.res_Nombre = residente.res_Nombre?.Trim() ?? string.Empty;
            actual.res_Apellido = residente.res_Apellido?.Trim() ?? string.Empty;
            actual.res_Direccion = residente.res_Direccion?.Trim() ?? string.Empty;
            actual.res_Telefono = residente.res_Telefono?.Trim() ?? string.Empty;
            actual.res_Correo = residente.res_Correo?.Trim() ?? string.Empty;
            actual.res_Observaciones = residente.res_Observaciones?.Trim() ?? string.Empty;
            actual.res_FechaUltimaEdicion = DateTime.Now;

            _repo.Update(actual);
            await _repo.SaveChangesAsync();
            return true;
        }

        // ---------- Helpers ----------
        private static string NormalizeCedula(string cedula)
        {
            if (string.IsNullOrWhiteSpace(cedula))
            throw new ArgumentException("La cédula es obligatoria.", nameof(cedula));
            // conservar guiones y espacios; solo recortar extremos
             return cedula.Trim();
        }

        private static void ValidarCamposObligatorios(RegistroResidente r)
        {
            if (r is null) throw new ArgumentNullException(nameof(r));
            if (string.IsNullOrWhiteSpace(r.res_Cedula))
                throw new ArgumentException("La cédula es obligatoria.");
            if (string.IsNullOrWhiteSpace(r.res_Nombre))
                throw new ArgumentException("El nombre es obligatorio.");
            if (string.IsNullOrWhiteSpace(r.res_Apellido))
                throw new ArgumentException("El apellido es obligatorio.");
        }

        // =========================================================
        //  API por DTO — IResidentServiceDto (implementación explícita)
        // =========================================================

        async Task<IEnumerable<ResidenteDTO>> IResidentServiceDto.ListarAsync()
        {
            var page = await _repo.ListPagedAsync(1, int.MaxValue);
            return page.Select(MapToDto);
        }

        async Task<(IEnumerable<ResidenteDTO> data, int total)> IResidentServiceDto.ListarPaginadoAsync(int pageNumber, int pageSize)
        {
            if (pageNumber < 1 || pageSize < 1)
                throw new ArgumentException("Parámetros de paginación inválidos.");

            var page = await _repo.ListPagedAsync(pageNumber, pageSize);
            var list = page.ToList();
            var totalEstimado = list.Count;
            return (list.Select(MapToDto), totalEstimado);
        }

        async Task<ResidenteDTO?> IResidentServiceDto.ObtenerPorCedulaAsync(string cedula)
        {
            if (string.IsNullOrWhiteSpace(cedula)) return null;

            var norm = NormalizeCedula(cedula);
            var entidad = await _repo.GetByCedulaAsync(norm);
            return entidad is null ? null : MapToDto(entidad);
        }

        async Task<IEnumerable<ResidenteDTO>> IResidentServiceDto.BuscarAsync(string query)
        {
            var q = _validator.NormalizarTexto(query ?? string.Empty);
            if (string.IsNullOrWhiteSpace(q)) return Enumerable.Empty<ResidenteDTO>();

            var lista = await _repo.SearchAsync(q);
            return lista.Select(MapToDto);
        }

        async Task<(bool ok, string? mensaje)> IResidentServiceDto.CrearAsync(ResidenteDTO dto)
        {
            try
            {
                if (dto is null) return (false, "El objeto recibido es nulo.");

                var (ok, errores) = _validator.ValidarResidente(dto);
                if (!ok) return (false, string.Join(" | ", errores));

                _validator.NormalizarDto(dto, mayusculas: false);

                if (await _repo.ExistsCedulaAsync(dto.Cedula))
                    return (false, $"La cédula {dto.Cedula} ya existe.");

                var entidad = MapToEntity(dto);
                await _repo.AddAsync(entidad);
                var rows = await _repo.SaveChangesAsync();
                return rows > 0 ? (true, null) : (false, "No se guardó el registro.");
            }
            catch (Exception ex)
            {
                return (false, $"Error al crear residente: {ex.Message}");
            }
        }

        async Task<(bool ok, string? mensaje)> IResidentServiceDto.ActualizarAsync(ResidenteDTO dto)
        {
            try
            {
                if (dto is null) return (false, "El objeto recibido es nulo.");

                var (ok, errores) = _validator.ValidarResidente(dto);
                if (!ok) return (false, string.Join(" | ", errores));

                _validator.NormalizarDto(dto, mayusculas: false);

                var existente = await _repo.GetByCedulaAsync(dto.Cedula);
                if (existente is null)
                    return (false, $"No existe un residente con cedula {dto.Cedula}.");

                // Asignaciones (null-safe)
                existente.res_Nombre = dto.Nombre ?? string.Empty;
                existente.res_Apellido = dto.Apellido ?? string.Empty;
                existente.res_Direccion = dto.Direccion ?? string.Empty;
                existente.res_Telefono = dto.Telefono ?? string.Empty;
                existente.res_Correo = dto.Correo ?? string.Empty;
                existente.res_Observaciones = dto.Observaciones ?? string.Empty;

                if (!string.IsNullOrWhiteSpace(dto.FotoPath))
                    existente.res_FotoPath = dto.FotoPath;

                if (!string.IsNullOrWhiteSpace(dto.QrCodePath))
                    existente.res_QrPath = dto.QrCodePath;

                existente.res_FechaUltimaEdicion = DateTime.Now;

                _repo.Update(existente);
                var rows = await _repo.SaveChangesAsync();
                return rows > 0 ? (true, null) : (false, "No se actualizo el registro.");
            }
            catch (Exception ex)
            {
                return (false, $"Error al actualizar residente: {ex.Message}");
            }
        }

        async Task<(bool ok, string? mensaje)> IResidentServiceDto.EliminarAsync(string cedula)
        {
            try
            {
                var c = NormalizeCedula(cedula);
                if (string.IsNullOrWhiteSpace(c))
                    return (false, "La cédula es obligatoria.");

                // Borrado robusto por PK (evita conflictos de tracking)
                var eliminado = await _repo.DeleteByCedulaAsync(c);
                if (!eliminado)
                {
                    var existe = await _repo.ExistsCedulaAsync(c);
                    return existe
                        ? (false, "No se eliminó el registro (concurrencia o restricción).")
                        : (false, $"No existe un residente con cédula {c}.");
                }
                return (true, null);
            }
            catch (Exception ex)
            {
                return (false, $"Error al eliminar residente: {ex.Message}");
            }
        }

        // =========================================================
        //  Mapeos privados DTO ↔ ENTIDAD
        // =============================================    ============
        private static ResidenteDTO MapToDto(RegistroResidente e)
        {
            return new ResidenteDTO
            {
                Cedula = e.res_Cedula,
                Nombre = e.res_Nombre,
                Apellido = e.res_Apellido,
                Direccion = e.res_Direccion,
                Telefono = e.res_Telefono,
                Correo = e.res_Correo,
                Observaciones = e.res_Observaciones,
                FechaRegistro = e.res_FechaRegistro,
                FotoPath = e.res_FotoPath,
                QrCodePath = e.res_QrPath
            };
        }

        private static RegistroResidente MapToEntity(ResidenteDTO d)
        {
            return new RegistroResidente
            {
                res_Cedula = d.Cedula ?? string.Empty,
                res_Nombre = d.Nombre ?? string.Empty,
                res_Apellido = d.Apellido ?? string.Empty,
                res_Direccion = d.Direccion ?? string.Empty,
                res_Telefono = d.Telefono ?? string.Empty,
                res_Correo = d.Correo ?? string.Empty,
                res_Observaciones = d.Observaciones ?? string.Empty,
                res_FechaRegistro = d.FechaRegistro == default ? DateTime.Now : d.FechaRegistro,
                res_FechaUltimaEdicion = DateTime.Now,
                res_FotoPath = string.IsNullOrWhiteSpace(d.FotoPath) ? null : d.FotoPath,
                res_QrPath = string.IsNullOrWhiteSpace(d.QrCodePath) ? null : d.QrCodePath
            };
        }
    }
}

