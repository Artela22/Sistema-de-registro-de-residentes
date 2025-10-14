using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Core.Entities;
using Core.Interfaces;

namespace Core.Services
{
    /// <summary>
    /// Lógica de negocio para gestión de residentes.
    /// </summary>
    public class ResidentService : IResidentService
    {
        private readonly IResidentRepository _repo;

        public ResidentService(IResidentRepository repo)
        {
            _repo = repo ?? throw new ArgumentNullException(nameof(repo));
        }

        public async Task<IEnumerable<RegistroResidente>> ListarAsync()
            => await _repo.GetAllAsync();

        public async Task<RegistroResidente> ObtenerPorCedulaAsync(string cedula)
            => await _repo.GetByCedulaAsync(NormalizeCedula(cedula));

        public async Task<IEnumerable<RegistroResidente>> BuscarPorApellidoAsync(string apellidoPrefix)
            => await _repo.SearchByApellidoAsync(apellidoPrefix?.Trim());

        public async Task<bool> CrearAsync(RegistroResidente residente)
        {
            ValidarCamposObligatorios(residente);

            var ced = NormalizeCedula(residente.res_Cedula);
            if (await _repo.ExistsCedulaAsync(ced)) return false;

            residente.res_Cedula = ced;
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

            actual.res_Nombre = residente.res_Nombre?.Trim();
            actual.res_Apellido = residente.res_Apellido?.Trim();
            actual.res_Direccion = residente.res_Direccion?.Trim();
            actual.res_Telefono = residente.res_Telefono?.Trim();
            actual.res_Correo = residente.res_Correo?.Trim();
            actual.res_Observaciones = residente.res_Observaciones?.Trim();

            _repo.Update(actual);
            await _repo.SaveChangesAsync();
            return true;
        }

        public async Task<bool> EliminarAsync(string cedula)
        {
            var ced = NormalizeCedula(cedula);
            var actual = await _repo.GetByCedulaAsync(ced);
            if (actual is null) return false;

            _repo.Delete(actual);
            await _repo.SaveChangesAsync();
            return true;
        }

        // ---------- Helpers ----------
        private static string NormalizeCedula(string cedula)
        {
            if (string.IsNullOrWhiteSpace(cedula))
                throw new ArgumentException("La cédula es obligatoria.", nameof(cedula));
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
    }
}
