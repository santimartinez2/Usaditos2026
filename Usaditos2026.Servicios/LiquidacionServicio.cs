using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.Options;
using Usaditos2026.BD.Datos.Entity;
using Usaditos2026.Repositorio.Interfaces;
using Usaditos2026.Servicios.Interfaces;
using Usaditos2026.Shared.DTOs;
using Usaditos2026.Shared.Excepciones;
using Usaditos2026.Shared.Utilidades;

namespace Usaditos2026.Servicios
{
    public class LiquidacionServicio : ILiquidacionServicio
    {
        private readonly ILiquidacionRepositorio _liquidacionRepositorio;
        private readonly IProveedoraRepositorio _proveedoraRepositorio;
        private readonly TiendaInfoDto _tiendaInfo;

        public LiquidacionServicio(
            ILiquidacionRepositorio liquidacionRepositorio,
            IProveedoraRepositorio proveedoraRepositorio,
            IOptions<TiendaInfoDto> tiendaInfo)
        {
            _liquidacionRepositorio = liquidacionRepositorio;
            _proveedoraRepositorio = proveedoraRepositorio;
            _tiendaInfo = tiendaInfo.Value;
        }

        public async Task<List<ResumenLiquidacionProveedoraDto>> ObtenerResumenMensualAsync(int anio, int mes)
        {
            ValidarPeriodo(anio, mes);

            var (desdeUtc, hastaExclusivaUtc) = CalcularVentanaUtcDelMes(anio, mes);

            var items = await _liquidacionRepositorio.ObtenerItemsConsignacionPorPeriodoAsync(desdeUtc, hastaExclusivaUtc);
            var liquidacionesPeriodo = await _liquidacionRepositorio.ObtenerLiquidacionesPorPeriodoAsync(anio, mes);

            var resumenesPorProveedora = new Dictionary<int, ResumenLiquidacionProveedoraDto>();

            foreach (var grupo in items.GroupBy(i => i.Producto.ProveedoraId!.Value))
            {
                var proveedora = grupo.First().Producto.Proveedora!;
                var listaItems = grupo.Select(i => new ItemLiquidacionDto
                {
                    ItemPedidoId = i.Id,
                    PedidoId = i.PedidoId,
                    FechaPedido = DateTime.SpecifyKind(i.Pedido.Fecha, DateTimeKind.Utc),
                    ProductoId = i.ProductoId,
                    NombreProducto = i.NombreProducto,
                    Cantidad = i.Cantidad,
                    PrecioUnitario = i.PrecioUnitario,
                    PorcentajeConsignanteAplicado = i.PorcentajeConsignanteAplicado ?? 0m,
                    MontoProveedora = i.MontoProveedora ?? 0m,
                    LiquidacionConsignacionId = i.LiquidacionConsignacionId
                }).ToList();

                var pendientes = listaItems.Where(x => !x.EstaLiquidado).ToList();
                var liquidados = listaItems.Where(x => x.EstaLiquidado).ToList();

                resumenesPorProveedora[proveedora.Id] = new ResumenLiquidacionProveedoraDto
                {
                    ProveedoraId = proveedora.Id,
                    NumeroProveedora = proveedora.NumeroProveedora,
                    NombreCompleto = proveedora.NombreCompleto,
                    WhatsApp = proveedora.WhatsApp,
                    Alias = proveedora.Alias,
                    Anio = anio,
                    Mes = mes,
                    CantidadPrendasPendientes = pendientes.Sum(x => x.Cantidad),
                    MontoPendiente = pendientes.Sum(x => x.MontoProveedora),
                    CantidadPrendasLiquidadas = liquidados.Sum(x => x.Cantidad),
                    MontoLiquidado = liquidados.Sum(x => x.MontoProveedora),
                    Items = listaItems
                };
            }

            // Adjuntar las liquidaciones ya registradas en el período
            foreach (var liq in liquidacionesPeriodo)
            {
                var liqDto = MapearAHistorialDto(liq);

                if (!resumenesPorProveedora.TryGetValue(liq.ProveedoraId, out var resumen))
                {
                    resumen = new ResumenLiquidacionProveedoraDto
                    {
                        ProveedoraId = liq.ProveedoraId,
                        NumeroProveedora = liq.Proveedora?.NumeroProveedora ?? string.Empty,
                        NombreCompleto = liq.Proveedora?.NombreCompleto ?? string.Empty,
                        WhatsApp = liq.Proveedora?.WhatsApp ?? string.Empty,
                        Alias = liq.Proveedora?.Alias ?? string.Empty,
                        Anio = anio,
                        Mes = mes,
                        CantidadPrendasLiquidadas = liq.CantidadPrendas,
                        MontoLiquidado = liq.MontoTotal
                    };
                    resumenesPorProveedora[liq.ProveedoraId] = resumen;
                }

                resumen.LiquidacionesRegistradas.Add(liqDto);
            }

            return resumenesPorProveedora.Values
                .OrderByDescending(r => r.TienePendiente)
                .ThenByDescending(r => r.MontoPendiente)
                .ThenBy(r => r.NumeroProveedora, StringComparer.OrdinalIgnoreCase)
                .ToList();
        }

        public async Task<LiquidacionHistorialDto> RegistrarPagoAsync(RegistrarLiquidacionDto dto)
        {
            if (dto is null)
                throw new ArgumentException("Los datos de liquidación son obligatorios.");
            if (dto.ProveedoraId <= 0)
                throw new ArgumentException("La proveedora es obligatoria.");

            ValidarPeriodo(dto.Anio, dto.Mes);

            var observaciones = string.IsNullOrWhiteSpace(dto.Observaciones) ? null : dto.Observaciones.Trim();
            if (observaciones is not null && observaciones.Length > 500)
                throw new ArgumentException("Las observaciones no pueden superar los 500 caracteres.");

            var proveedora = await _proveedoraRepositorio.ObtenerPorIdAsync(dto.ProveedoraId)
                ?? throw new KeyNotFoundException("La proveedora no existe.");

            var (desdeUtc, hastaExclusivaUtc) = CalcularVentanaUtcDelMes(dto.Anio, dto.Mes);

            // Transacción para garantizar idempotencia: ningún ítem puede liquidarse dos veces.
            var transaccion = await _liquidacionRepositorio.IniciarTransaccionAsync();
            await using (transaccion)
            {
                try
                {
                    var itemsPendientes = await _liquidacionRepositorio.ObtenerItemsPendientesParaLiquidarAsync(
                        dto.ProveedoraId, desdeUtc, hastaExclusivaUtc);

                    if (itemsPendientes.Count == 0)
                    {
                        throw new LiquidacionInvalidaException(
                            "No hay prendas pendientes de liquidar para esta proveedora en el período seleccionado.");
                    }

                    var liquidacion = new LiquidacionConsignacion
                    {
                        ProveedoraId = dto.ProveedoraId,
                        Anio = dto.Anio,
                        Mes = dto.Mes,
                        MontoTotal = itemsPendientes.Sum(i => i.MontoProveedora!.Value),
                        CantidadPrendas = itemsPendientes.Sum(i => i.Cantidad),
                        FechaPago = DateTime.UtcNow,
                        Observaciones = observaciones
                    };

                    await _liquidacionRepositorio.AgregarLiquidacionAsync(liquidacion);
                    await _liquidacionRepositorio.GuardarCambiosAsync();

                    foreach (var item in itemsPendientes)
                    {
                        item.LiquidacionConsignacionId = liquidacion.Id;
                    }

                    await _liquidacionRepositorio.GuardarCambiosAsync();
                    await transaccion.CommitAsync();

                    liquidacion.Proveedora = proveedora;
                    return MapearAHistorialDto(liquidacion);
                }
                catch
                {
                    await transaccion.RollbackAsync();
                    throw;
                }
            }
        }

        public async Task<List<LiquidacionHistorialDto>> ObtenerHistorialAsync(int? proveedoraId = null)
        {
            if (proveedoraId.HasValue && proveedoraId.Value <= 0)
                throw new ArgumentException("El identificador de proveedora es inválido.");

            var historial = await _liquidacionRepositorio.ObtenerHistorialAsync(proveedoraId);
            return historial.Select(MapearAHistorialDto).ToList();
        }

        private (DateTime DesdeUtc, DateTime HastaExclusivaUtc) CalcularVentanaUtcDelMes(int anio, int mes)
        {
            var inicioLocal = new DateTime(anio, mes, 1, 0, 0, 0, DateTimeKind.Unspecified);
            var finExclusivoLocal = inicioLocal.AddMonths(1);

            var desdeUtc = FechaHelper.LocalAUtc(inicioLocal, _tiendaInfo.ZonaHoraria);
            var hastaExclusivaUtc = FechaHelper.LocalAUtc(finExclusivoLocal, _tiendaInfo.ZonaHoraria);
            return (desdeUtc, hastaExclusivaUtc);
        }

        private static void ValidarPeriodo(int anio, int mes)
        {
            if (anio < 2020 || anio > 2100)
                throw new ArgumentException("El año indicado no es válido.");
            if (mes < 1 || mes > 12)
                throw new ArgumentException("El mes debe estar entre 1 y 12.");
        }

        private static LiquidacionHistorialDto MapearAHistorialDto(LiquidacionConsignacion l)
        {
            return new LiquidacionHistorialDto
            {
                Id = l.Id,
                ProveedoraId = l.ProveedoraId,
                NumeroProveedora = l.Proveedora?.NumeroProveedora ?? string.Empty,
                NombreProveedora = l.Proveedora?.NombreCompleto ?? string.Empty,
                AliasProveedora = l.Proveedora?.Alias ?? string.Empty,
                WhatsAppProveedora = l.Proveedora?.WhatsApp ?? string.Empty,
                Anio = l.Anio,
                Mes = l.Mes,
                MontoTotal = l.MontoTotal,
                CantidadPrendas = l.CantidadPrendas,
                FechaPago = DateTime.SpecifyKind(l.FechaPago, DateTimeKind.Utc),
                Observaciones = l.Observaciones
            };
        }
    }
}
