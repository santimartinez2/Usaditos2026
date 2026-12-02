using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Usaditos2026.BD.Datos;
using Usaditos2026.BD.Datos.Entity;
using Usaditos2026.Repositorio.Interfaces;
using Usaditos2026.Shared.Constantes;

namespace Usaditos2026.Repositorio
{
    public class LiquidacionRepositorio : ILiquidacionRepositorio
    {
        private readonly AppDbContext _context;

        public LiquidacionRepositorio(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IDbContextTransaction> IniciarTransaccionAsync()
        {
            return await _context.Database.BeginTransactionAsync();
        }

        public async Task<List<ItemPedido>> ObtenerItemsConsignacionPorPeriodoAsync(
            DateTime fechaDesdeUtc,
            DateTime fechaHastaExclusivaUtc,
            int? proveedoraId = null)
        {
            IQueryable<ItemPedido> query = _context.ItemsPedido
                .AsNoTracking()
                .Include(i => i.Pedido)
                .Include(i => i.Producto)
                    .ThenInclude(p => p.Proveedora)
                .Include(i => i.LiquidacionConsignacion)
                .Where(i =>
                    i.Producto.ProveedoraId != null &&
                    i.Producto.Estado != EstadoPrenda.Devuelta &&
                    i.MontoProveedora != null &&
                    i.MontoProveedora > 0 &&
                    i.Pedido.Fecha >= fechaDesdeUtc &&
                    i.Pedido.Fecha < fechaHastaExclusivaUtc &&
                    i.Pedido.Estado != PedidoConstantes.EstadoCancelado &&
                    (i.Pedido.EstadoPago == EstadoPago.Pagado || i.Pedido.Estado == PedidoConstantes.EstadoEntregado));

            if (proveedoraId.HasValue)
                query = query.Where(i => i.Producto.ProveedoraId == proveedoraId.Value);

            return await query
                .OrderBy(i => i.Pedido.Fecha)
                .ThenBy(i => i.Id)
                .ToListAsync();
        }

        public async Task<List<ItemPedido>> ObtenerItemsPendientesParaLiquidarAsync(
            int proveedoraId,
            DateTime fechaDesdeUtc,
            DateTime fechaHastaExclusivaUtc)
        {
            return await _context.ItemsPedido
                .Include(i => i.Pedido)
                .Include(i => i.Producto)
                .Where(i =>
                    i.LiquidacionConsignacionId == null &&
                    i.Producto.ProveedoraId == proveedoraId &&
                    i.Producto.Estado != EstadoPrenda.Devuelta &&
                    i.MontoProveedora != null &&
                    i.MontoProveedora > 0 &&
                    i.Pedido.Fecha >= fechaDesdeUtc &&
                    i.Pedido.Fecha < fechaHastaExclusivaUtc &&
                    i.Pedido.Estado != PedidoConstantes.EstadoCancelado &&
                    (i.Pedido.EstadoPago == EstadoPago.Pagado || i.Pedido.Estado == PedidoConstantes.EstadoEntregado))
                .OrderBy(i => i.Pedido.Fecha)
                .ThenBy(i => i.Id)
                .ToListAsync();
        }

        public async Task<List<LiquidacionConsignacion>> ObtenerLiquidacionesPorPeriodoAsync(int anio, int mes)
        {
            return await _context.LiquidacionesConsignacion
                .AsNoTracking()
                .Include(l => l.Proveedora)
                .Where(l => l.Anio == anio && l.Mes == mes)
                .OrderByDescending(l => l.FechaPago)
                .ThenByDescending(l => l.Id)
                .ToListAsync();
        }

        public async Task<List<LiquidacionConsignacion>> ObtenerHistorialAsync(int? proveedoraId = null)
        {
            IQueryable<LiquidacionConsignacion> query = _context.LiquidacionesConsignacion
                .AsNoTracking()
                .Include(l => l.Proveedora);

            if (proveedoraId.HasValue)
                query = query.Where(l => l.ProveedoraId == proveedoraId.Value);

            return await query
                .OrderByDescending(l => l.FechaPago)
                .ThenByDescending(l => l.Id)
                .ToListAsync();
        }

        public async Task AgregarLiquidacionAsync(LiquidacionConsignacion liquidacion)
        {
            await _context.LiquidacionesConsignacion.AddAsync(liquidacion);
        }

        public async Task GuardarCambiosAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
