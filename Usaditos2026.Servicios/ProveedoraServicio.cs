using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Usaditos2026.BD.Datos.Entity;
using Usaditos2026.Repositorio.Interfaces;
using Usaditos2026.Servicios.Interfaces;
using Usaditos2026.Shared.DTOs;
using Usaditos2026.Shared.Excepciones;

namespace Usaditos2026.Servicios
{
    public class ProveedoraServicio : IProveedoraServicio
    {
        private readonly IProveedoraRepositorio _proveedoraRepositorio;

        public ProveedoraServicio(IProveedoraRepositorio proveedoraRepositorio)
        {
            _proveedoraRepositorio = proveedoraRepositorio;
        }

        public async Task<List<ProveedoraDto>> ListarAsync(string? busqueda = null, bool? soloActivas = null)
        {
            var proveedoras = await _proveedoraRepositorio.ListarAsync(busqueda, soloActivas);
            var ids = proveedoras.Select(p => p.Id).ToArray();
            var conteos = await _proveedoraRepositorio.ObtenerConteosPrendasAsync(ids);

            return proveedoras.Select(p =>
            {
                conteos.TryGetValue(p.Id, out var c);
                return MapearADto(p, c.Disponibles, c.Vendidas, c.Devueltas, c.Total);
            }).ToList();
        }

        public async Task<ProveedoraDto> ObtenerPorIdAsync(int id)
        {
            var proveedora = await _proveedoraRepositorio.ObtenerPorIdAsync(id)
                ?? throw new KeyNotFoundException("La proveedora no existe.");

            var conteos = await _proveedoraRepositorio.ObtenerConteosPrendasAsync(new[] { proveedora.Id });
            conteos.TryGetValue(proveedora.Id, out var c);

            return MapearADto(proveedora, c.Disponibles, c.Vendidas, c.Devueltas, c.Total);
        }

        public async Task<ProveedoraDto> CrearAsync(CrearEditarProveedoraDto dto)
        {
            var datos = ValidarDatos(dto);
            await ValidarNumeroUnicoAsync(datos.NumeroProveedora);

            var proveedora = new Proveedora
            {
                NumeroProveedora = datos.NumeroProveedora,
                NombreCompleto = datos.NombreCompleto,
                WhatsApp = datos.WhatsApp,
                Alias = datos.Alias,
                Observaciones = datos.Observaciones,
                Activa = dto.Activa,
                FechaAlta = DateTime.UtcNow
            };

            await _proveedoraRepositorio.AgregarAsync(proveedora);
            await _proveedoraRepositorio.GuardarCambiosAsync();

            return MapearADto(proveedora, 0, 0, 0, 0);
        }

        public async Task<ProveedoraDto> ModificarAsync(int id, CrearEditarProveedoraDto dto)
        {
            var proveedora = await _proveedoraRepositorio.ObtenerPorIdAsync(id)
                ?? throw new KeyNotFoundException("La proveedora no existe.");

            var datos = ValidarDatos(dto);
            await ValidarNumeroUnicoAsync(datos.NumeroProveedora, id);

            proveedora.NumeroProveedora = datos.NumeroProveedora;
            proveedora.NombreCompleto = datos.NombreCompleto;
            proveedora.WhatsApp = datos.WhatsApp;
            proveedora.Alias = datos.Alias;
            proveedora.Observaciones = datos.Observaciones;
            proveedora.Activa = dto.Activa;

            await _proveedoraRepositorio.GuardarCambiosAsync();

            var conteos = await _proveedoraRepositorio.ObtenerConteosPrendasAsync(new[] { proveedora.Id });
            conteos.TryGetValue(proveedora.Id, out var c);
            return MapearADto(proveedora, c.Disponibles, c.Vendidas, c.Devueltas, c.Total);
        }

        public async Task<ProveedoraDto> CambiarEstadoActivaAsync(int id, bool activa)
        {
            var proveedora = await _proveedoraRepositorio.ObtenerPorIdAsync(id)
                ?? throw new KeyNotFoundException("La proveedora no existe.");

            proveedora.Activa = activa;
            await _proveedoraRepositorio.GuardarCambiosAsync();

            var conteos = await _proveedoraRepositorio.ObtenerConteosPrendasAsync(new[] { proveedora.Id });
            conteos.TryGetValue(proveedora.Id, out var c);
            return MapearADto(proveedora, c.Disponibles, c.Vendidas, c.Devueltas, c.Total);
        }

        private async Task ValidarNumeroUnicoAsync(string numeroProveedora, int? idExcluido = null)
        {
            var existente = await _proveedoraRepositorio.ObtenerPorNumeroAsync(numeroProveedora);
            if (existente is not null && existente.Id != idExcluido)
            {
                throw new ProveedoraDuplicadaException(
                    $"Ya existe una proveedora registrada con el número de etiqueta '{numeroProveedora}'.");
            }
        }

        private static (
            string NumeroProveedora,
            string NombreCompleto,
            string WhatsApp,
            string Alias,
            string? Observaciones) ValidarDatos(CrearEditarProveedoraDto dto)
        {
            if (dto is null)
                throw new ArgumentException("Los datos de la proveedora son obligatorios.");

            var numero = dto.NumeroProveedora?.Trim() ?? string.Empty;
            if (numero.Length == 0)
                throw new ArgumentException("El número de proveedora (etiqueta) es obligatorio.");
            if (numero.Length > 20)
                throw new ArgumentException("El número de proveedora no puede superar los 20 caracteres.");

            var nombre = dto.NombreCompleto?.Trim() ?? string.Empty;
            if (nombre.Length == 0)
                throw new ArgumentException("El nombre y apellido son obligatorios.");
            if (nombre.Length > 120)
                throw new ArgumentException("El nombre completo no puede superar los 120 caracteres.");

            var whatsapp = dto.WhatsApp?.Trim() ?? string.Empty;
            if (whatsapp.Length == 0)
                throw new ArgumentException("El número de WhatsApp es obligatorio.");
            if (whatsapp.Length > 30)
                throw new ArgumentException("El WhatsApp no puede superar los 30 caracteres.");
            if (whatsapp.Count(char.IsDigit) < 6)
                throw new ArgumentException("El WhatsApp debe tener al menos 6 dígitos.");

            var alias = dto.Alias?.Trim() ?? string.Empty;
            if (alias.Length == 0)
                throw new ArgumentException("El alias bancario es obligatorio.");
            if (alias.Length > 100)
                throw new ArgumentException("El alias bancario no puede superar los 100 caracteres.");

            var observaciones = string.IsNullOrWhiteSpace(dto.Observaciones) ? null : dto.Observaciones.Trim();
            if (observaciones is not null && observaciones.Length > 500)
                throw new ArgumentException("Las observaciones no pueden superar los 500 caracteres.");

            return (numero, nombre, whatsapp, alias, observaciones);
        }

        private static ProveedoraDto MapearADto(
            Proveedora proveedora,
            int disponibles,
            int vendidas,
            int devueltas,
            int total)
        {
            return new ProveedoraDto
            {
                Id = proveedora.Id,
                NumeroProveedora = proveedora.NumeroProveedora,
                NombreCompleto = proveedora.NombreCompleto,
                WhatsApp = proveedora.WhatsApp,
                Alias = proveedora.Alias,
                Observaciones = proveedora.Observaciones,
                Activa = proveedora.Activa,
                FechaAlta = DateTime.SpecifyKind(proveedora.FechaAlta, DateTimeKind.Utc),
                CantidadPrendasDisponibles = disponibles,
                CantidadPrendasVendidas = vendidas,
                CantidadPrendasDevueltas = devueltas,
                CantidadPrendasTotal = total
            };
        }
    }
}
