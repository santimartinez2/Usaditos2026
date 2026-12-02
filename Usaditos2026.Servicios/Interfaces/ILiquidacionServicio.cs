using System.Collections.Generic;
using System.Threading.Tasks;
using Usaditos2026.Shared.DTOs;

namespace Usaditos2026.Servicios.Interfaces
{
    public interface ILiquidacionServicio
    {
        Task<List<ResumenLiquidacionProveedoraDto>> ObtenerResumenMensualAsync(int anio, int mes);
        Task<LiquidacionHistorialDto> RegistrarPagoAsync(RegistrarLiquidacionDto dto);
        Task<List<LiquidacionHistorialDto>> ObtenerHistorialAsync(int? proveedoraId = null);
    }
}
