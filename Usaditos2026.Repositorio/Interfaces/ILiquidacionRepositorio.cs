using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore.Storage;
using Usaditos2026.BD.Datos.Entity;

namespace Usaditos2026.Repositorio.Interfaces
{
    public interface ILiquidacionRepositorio
    {
        Task<IDbContextTransaction> IniciarTransaccionAsync();
        Task<List<ItemPedido>> ObtenerItemsConsignacionPorPeriodoAsync(
            DateTime fechaDesdeUtc,
            DateTime fechaHastaExclusivaUtc,
            int? proveedoraId = null);
        Task<List<ItemPedido>> ObtenerItemsPendientesParaLiquidarAsync(
            int proveedoraId,
            DateTime fechaDesdeUtc,
            DateTime fechaHastaExclusivaUtc);
        Task<List<LiquidacionConsignacion>> ObtenerLiquidacionesPorPeriodoAsync(int anio, int mes);
        Task<List<LiquidacionConsignacion>> ObtenerHistorialAsync(int? proveedoraId = null);
        Task AgregarLiquidacionAsync(LiquidacionConsignacion liquidacion);
        Task GuardarCambiosAsync();
    }
}
