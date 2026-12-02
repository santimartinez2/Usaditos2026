using System.Collections.Generic;
using System.Threading.Tasks;
using Usaditos2026.Shared.DTOs;

namespace Usaditos2026.Servicios.Interfaces
{
    public interface IProveedoraServicio
    {
        Task<List<ProveedoraDto>> ListarAsync(string? busqueda = null, bool? soloActivas = null);
        Task<ProveedoraDto> ObtenerPorIdAsync(int id);
        Task<ProveedoraDto> CrearAsync(CrearEditarProveedoraDto dto);
        Task<ProveedoraDto> ModificarAsync(int id, CrearEditarProveedoraDto dto);
        Task<ProveedoraDto> CambiarEstadoActivaAsync(int id, bool activa);
    }
}
