// File: Core/Helpers/ValidationHelper.cs
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using Core.DTOs;

namespace Core.Helpers
{
    /// <summary>
    /// Validador utilitario instanciable para reglas de negocio de residentes.
    /// Pensado para reuso desde servicios y/o ViewModels.
    /// </summary>
    public class ValidationHelper
    {
        // Reglas por defecto (pueden extraerse a config si se requiere en el futuro)
        public int CedulaMinLen { get; }
        public int CedulaMaxLen { get; }
        public int TelefonoMinLen { get; }

        // Regex compilados para rendimiento
        private static readonly Regex CedulaRegex = new(@"^[0-9\-]+$", RegexOptions.Compiled);
        private static readonly Regex TelefonoRegex = new(@"^[0-9]+$", RegexOptions.Compiled);
        // Patrón de correo (general y razonable sin ser excesivo)
        private static readonly Regex EmailRegex = new(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", RegexOptions.Compiled | RegexOptions.IgnoreCase);

        public ValidationHelper(int cedulaMinLen = 6, int cedulaMaxLen = 12, int telefonoMinLen = 8)
        {
            if (cedulaMinLen <= 0 || cedulaMaxLen <= 0 || telefonoMinLen <= 0)
                throw new ArgumentOutOfRangeException(nameof(cedulaMinLen), "Las longitudes deben ser > 0");

            if (cedulaMinLen > cedulaMaxLen)
                throw new ArgumentException("CedulaMinLen no puede ser mayor que CedulaMaxLen.");

            CedulaMinLen = cedulaMinLen;
            CedulaMaxLen = cedulaMaxLen;
            TelefonoMinLen = telefonoMinLen;
        }

        // -------------------------
        // Normalización / Saneos
        // -------------------------
        public string NormalizarTexto(string input)
        {
            if (string.IsNullOrWhiteSpace(input)) return string.Empty;
            // Trim, colapsar espacios múltiples internos y quitar espacios invisibles
            var trimmed = input.Trim();
            var collapsed = Regex.Replace(trimmed, @"\s{2,}", " ");
            return collapsed;
        }

        public string SaneizarSoloDigitos(string input)
            => new string((input ?? string.Empty).Where(char.IsDigit).ToArray());

        public string SaneizarDigitosYGuiones(string input)
            => new string((input ?? string.Empty).Where(c => char.IsDigit(c) || c == '-').ToArray());

        // -------------------------
        // Validaciones unitarias
        // -------------------------
        public bool EsCedulaValida(string cedula)
        {
            var c = NormalizarTexto(cedula);
            if (string.IsNullOrEmpty(c)) return false;
            if (!CedulaRegex.IsMatch(c)) return false;
            return c.Length >= CedulaMinLen && c.Length <= CedulaMaxLen;
        }

        public bool EsTelefonoValido(string telefono)
        {
            var t = NormalizarTexto(telefono);
            if (string.IsNullOrEmpty(t)) return false;
            if (!TelefonoRegex.IsMatch(t)) return false;
            return t.Length >= TelefonoMinLen;
        }

        public bool EsCorreoValido(string correo)
        {
            var e = NormalizarTexto(correo);
            if (string.IsNullOrEmpty(e)) return false;
            return EmailRegex.IsMatch(e);
        }

        public bool CamposObligatoriosCompletos(ResidenteDTO dto)
        {
            if (dto is null) return false;

            return !string.IsNullOrWhiteSpace(dto.Cedula)
                && !string.IsNullOrWhiteSpace(dto.Nombre)
                && !string.IsNullOrWhiteSpace(dto.Apellido)
                && !string.IsNullOrWhiteSpace(dto.Direccion);
        }

        // -------------------------
        // Validación compuesta
        // -------------------------
        /// <summary>
        /// Devuelve la lista de errores de validación encontrados en el DTO.
        /// Retorna vacía si todo es válido.
        /// </summary>
        public List<string> ObtenerErroresValidacion(ResidenteDTO dto)
        {
            var errores = new List<string>();
            if (dto is null)
            {
                errores.Add("El objeto de residente es nulo.");
                return errores;
            }

            // Normalizamos soft para validación (sin mutar el DTO original aquí)
            var cedula = NormalizarTexto(dto.Cedula);
            var nombre = NormalizarTexto(dto.Nombre);
            var apellido = NormalizarTexto(dto.Apellido);
            var direccion = NormalizarTexto(dto.Direccion);
            var telefono = NormalizarTexto(dto.Telefono);
            var correo = NormalizarTexto(dto.Correo);

            // Campos obligatorios
            if (string.IsNullOrWhiteSpace(cedula)) errores.Add("La cédula es obligatoria.");
            if (string.IsNullOrWhiteSpace(nombre)) errores.Add("El nombre es obligatorio.");
            if (string.IsNullOrWhiteSpace(apellido)) errores.Add("El apellido es obligatorio.");
            if (string.IsNullOrWhiteSpace(direccion)) errores.Add("La dirección es obligatoria.");

            // Reglas específicas
            if (!string.IsNullOrWhiteSpace(cedula) && !EsCedulaValida(cedula))
                errores.Add($"La cédula debe contener solo números y guiones, con longitud entre {CedulaMinLen} y {CedulaMaxLen}.");

            if (!string.IsNullOrWhiteSpace(telefono) && !EsTelefonoValido(telefono))
                errores.Add($"El teléfono debe contener solo dígitos y tener al menos {TelefonoMinLen} caracteres.");

            if (!string.IsNullOrWhiteSpace(correo) && !EsCorreoValido(correo))
                errores.Add("El correo no tiene un formato válido.");

            return errores;
        }

        /// <summary>
        /// Valida y retorna el resultado en una tupla (ok, errores[]).
        /// </summary>
        public (bool ok, string[] errores) ValidarResidente(ResidenteDTO dto)
        {
            var errores = ObtenerErroresValidacion(dto);
            return (errores.Count == 0, errores.ToArray());
        }

        // -------------------------
        // Normalización fuerte (opcional para usar antes de persistir)
        // -------------------------
        /// <summary>
        /// Normaliza el DTO IN-PLACE (mayúsculas opcionales, trim, saneos),
        /// útil para homogeneizar datos antes de mapear a la entidad.
        /// </summary>
        public void NormalizarDto(ResidenteDTO dto, bool mayusculas = false)
        {
            if (dto is null) return;

            dto.Cedula = SaneizarDigitosYGuiones(NormalizarTexto(dto.Cedula));
            dto.Nombre = NormalizarTexto(dto.Nombre);
            dto.Apellido = NormalizarTexto(dto.Apellido);
            dto.Direccion = NormalizarTexto(dto.Direccion);
            dto.Telefono = SaneizarSoloDigitos(NormalizarTexto(dto.Telefono));
            dto.Correo = NormalizarTexto(dto.Correo);
            dto.Observaciones = NormalizarTexto(dto.Observaciones);

            if (mayusculas)
            {
                dto.Nombre = dto.Nombre.ToUpperInvariant();
                dto.Apellido = dto.Apellido.ToUpperInvariant();
                dto.Direccion = dto.Direccion.ToUpperInvariant();
                dto.Observaciones = dto.Observaciones.ToUpperInvariant();
            }
        }
    }
}
