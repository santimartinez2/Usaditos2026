using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Usaditos2026.BD.Datos.Entity;
using Usaditos2026.Repositorio;
using Usaditos2026.Servicios;
using Usaditos2026.Shared.Constantes;
using Usaditos2026.Shared.DTOs;
using Usaditos2026.Shared.Excepciones;
using Usaditos2026.Tests.Helpers;
using Xunit;

namespace Usaditos2026.Tests.Servicios
{
    public class LiquidacionServicioTests : TestBase
    {
        private readonly LiquidacionServicio _liquidacionServicio;

        public LiquidacionServicioTests()
        {
            var liquidacionRepo = new LiquidacionRepositorio(Context);
            var proveedoraRepo = new ProveedoraRepositorio(Context);
            var tiendaInfo = Options.Create(new TiendaInfoDto
            {
                ZonaHoraria = "America/Argentina/Cordoba"
            });

            _liquidacionServicio = new LiquidacionServicio(liquidacionRepo, proveedoraRepo, tiendaInfo);
        }

        [Fact]
        public async Task ObtenerResumenMensualYRegistrarPago_MarcaItemsYEvitaDobleLiquidacion()
        {
            // Arrange
            var cliente = await CrearClienteAsync("Comprador", "comprador@test.com");
            var catRopa = await CrearCategoriaAsync("Remeras", "Ropa", 50m);
            var catJuguetes = await CrearCategoriaAsync("Juguetes", "Juguetes", 60m);

            var prov = await CrearProveedoraAsync("14", "Sofía Morales", "3534555555", "SOFIA.MORALES.MP");

            var prodRopa = await CrearProductoAsync(catRopa.Id, "Vestido Floreado", 10000m, 1, true, proveedoraId: prov.Id, porcentajeConsignante: 50m);
            var prodJuguete = await CrearProductoAsync(catJuguetes.Id, "Rompecabezas", 5000m, 1, true, proveedoraId: prov.Id, porcentajeConsignante: 60m);
            var prodDevuelto = await CrearProductoAsync(catRopa.Id, "Campera Devuelta", 12000m, 0, false, estado: EstadoPrenda.Devuelta, proveedoraId: prov.Id, porcentajeConsignante: 50m);

            var fechaNoviembreUtc = new DateTime(2026, 11, 15, 15, 0, 0, DateTimeKind.Utc);
            var fechaOctubreUtc = new DateTime(2026, 10, 20, 15, 0, 0, DateTimeKind.Utc);

            // 1. Pedido válido y pagado en noviembre -> ENTRA (5000 + 3000 = 8000)
            var pedidoPagado = new Pedido
            {
                ClienteId = cliente.Id,
                Fecha = fechaNoviembreUtc,
                Estado = PedidoConstantes.EstadoEntregado,
                EstadoPago = EstadoPago.Pagado,
                FechaPago = fechaNoviembreUtc,
                Total = 15000m,
                TelefonoContacto = "3534000000",
                Items = new List<ItemPedido>
                {
                    new ItemPedido
                    {
                        ProductoId = prodRopa.Id,
                        NombreProducto = prodRopa.Nombre,
                        Cantidad = 1,
                        PrecioUnitario = 10000m,
                        PorcentajeConsignanteAplicado = 50m,
                        MontoProveedora = 5000m
                    },
                    new ItemPedido
                    {
                        ProductoId = prodJuguete.Id,
                        NombreProducto = prodJuguete.Nombre,
                        Cantidad = 1,
                        PrecioUnitario = 5000m,
                        PorcentajeConsignanteAplicado = 60m,
                        MontoProveedora = 3000m
                    }
                }
            };

            // 2. Pedido cancelado en noviembre -> NO ENTRA
            var pedidoCancelado = new Pedido
            {
                ClienteId = cliente.Id,
                Fecha = fechaNoviembreUtc,
                Estado = PedidoConstantes.EstadoCancelado,
                EstadoPago = EstadoPago.Pagado,
                Total = 10000m,
                TelefonoContacto = "3534000000",
                Items = new List<ItemPedido>
                {
                    new ItemPedido
                    {
                        ProductoId = prodRopa.Id,
                        NombreProducto = prodRopa.Nombre,
                        Cantidad = 1,
                        PrecioUnitario = 10000m,
                        PorcentajeConsignanteAplicado = 50m,
                        MontoProveedora = 5000m
                    }
                }
            };

            // 3. Pedido sin pagar (Pendiente) en noviembre -> NO ENTRA
            var pedidoPendiente = new Pedido
            {
                ClienteId = cliente.Id,
                Fecha = fechaNoviembreUtc,
                Estado = PedidoConstantes.EstadoConfirmado,
                EstadoPago = EstadoPago.Pendiente,
                Total = 10000m,
                TelefonoContacto = "3534000000",
                Items = new List<ItemPedido>
                {
                    new ItemPedido
                    {
                        ProductoId = prodRopa.Id,
                        NombreProducto = prodRopa.Nombre,
                        Cantidad = 1,
                        PrecioUnitario = 10000m,
                        PorcentajeConsignanteAplicado = 50m,
                        MontoProveedora = 5000m
                    }
                }
            };

            // 4. Pedido pagado con prenda en estado Devuelta -> NO ENTRA
            var pedidoConDevuelta = new Pedido
            {
                ClienteId = cliente.Id,
                Fecha = fechaNoviembreUtc,
                Estado = PedidoConstantes.EstadoConfirmado,
                EstadoPago = EstadoPago.Pagado,
                Total = 12000m,
                TelefonoContacto = "3534000000",
                Items = new List<ItemPedido>
                {
                    new ItemPedido
                    {
                        ProductoId = prodDevuelto.Id,
                        NombreProducto = prodDevuelto.Nombre,
                        Cantidad = 1,
                        PrecioUnitario = 12000m,
                        PorcentajeConsignanteAplicado = 50m,
                        MontoProveedora = 6000m
                    }
                }
            };

            // 5. Pedido pagado de otro mes (octubre) -> NO ENTRA en noviembre
            var pedidoOctubre = new Pedido
            {
                ClienteId = cliente.Id,
                Fecha = fechaOctubreUtc,
                Estado = PedidoConstantes.EstadoEntregado,
                EstadoPago = EstadoPago.Pagado,
                Total = 10000m,
                TelefonoContacto = "3534000000",
                Items = new List<ItemPedido>
                {
                    new ItemPedido
                    {
                        ProductoId = prodRopa.Id,
                        NombreProducto = prodRopa.Nombre,
                        Cantidad = 1,
                        PrecioUnitario = 10000m,
                        PorcentajeConsignanteAplicado = 50m,
                        MontoProveedora = 5000m
                    }
                }
            };

            Context.Pedidos.AddRange(pedidoPagado, pedidoCancelado, pedidoPendiente, pedidoConDevuelta, pedidoOctubre);
            await Context.SaveChangesAsync();

            // Act 1: Consultar resumen de noviembre 2026 antes de liquidar
            var resumenAntes = await _liquidacionServicio.ObtenerResumenMensualAsync(2026, 11);

            // Assert 1
            var filaAntes = Assert.Single(resumenAntes);
            Assert.Equal(prov.Id, filaAntes.ProveedoraId);
            Assert.Equal(2, filaAntes.CantidadPrendasPendientes);
            Assert.Equal(8000m, filaAntes.MontoPendiente);
            Assert.Equal(0m, filaAntes.MontoLiquidado);
            Assert.True(filaAntes.TienePendiente);
            Assert.False(filaAntes.EstaLiquidado);

            // Act 2: Registrar pago de la liquidación
            var liquidacion = await _liquidacionServicio.RegistrarPagoAsync(new RegistrarLiquidacionDto
            {
                ProveedoraId = prov.Id,
                Anio = 2026,
                Mes = 11,
                Observaciones = "Transferencia MP enviada"
            });

            // Assert 2: Monto exacto, cantidad exacta e ítems marcados
            Assert.Equal(8000m, liquidacion.MontoTotal);
            Assert.Equal(2, liquidacion.CantidadPrendas);
            Assert.Equal("Transferencia MP enviada", liquidacion.Observaciones);

            var itemsMarcados = await Context.ItemsPedido
                .Where(i => i.PedidoId == pedidoPagado.Id)
                .ToListAsync();
            Assert.All(itemsMarcados, i => Assert.Equal(liquidacion.Id, i.LiquidacionConsignacionId));

            // Act 3: Resumen luego de liquidar muestra 0 pendiente y 8000 liquidado
            var resumenDespues = await _liquidacionServicio.ObtenerResumenMensualAsync(2026, 11);
            var filaDespues = Assert.Single(resumenDespues);
            Assert.Equal(0m, filaDespues.MontoPendiente);
            Assert.Equal(8000m, filaDespues.MontoLiquidado);
            Assert.False(filaDespues.TienePendiente);
            Assert.True(filaDespues.EstaLiquidado);

            // Act & Assert 4: Idempotencia — intentar liquidar de nuevo el mismo período lanza LiquidacionInvalidaException
            await Assert.ThrowsAsync<LiquidacionInvalidaException>(() =>
                _liquidacionServicio.RegistrarPagoAsync(new RegistrarLiquidacionDto
                {
                    ProveedoraId = prov.Id,
                    Anio = 2026,
                    Mes = 11
                }));

            // Act & Assert 5: Historial devuelve la liquidación registrada
            var historial = await _liquidacionServicio.ObtenerHistorialAsync(prov.Id);
            var registroHist = Assert.Single(historial);
            Assert.Equal(liquidacion.Id, registroHist.Id);
            Assert.Equal(8000m, registroHist.MontoTotal);
        }
    }
}
