using Usaditos2026.Repositorio;
using Usaditos2026.Servicios;
using Usaditos2026.Shared.Constantes;
using Usaditos2026.Shared.DTOs;
using Usaditos2026.Shared.Excepciones;
using Usaditos2026.Tests.Helpers;
using Xunit;

namespace Usaditos2026.Tests.Servicios
{
    public class ProveedoraServicioTests : TestBase
    {
        private readonly ProveedoraServicio _proveedoraServicio;

        public ProveedoraServicioTests()
        {
            var repo = new ProveedoraRepositorio(Context);
            _proveedoraServicio = new ProveedoraServicio(repo);
        }

        [Fact]
        public async Task CrearAsync_ConNumeroProveedoraDuplicado_LanzaProveedoraDuplicadaException()
        {
            // Arrange
            await _proveedoraServicio.CrearAsync(new CrearEditarProveedoraDto
            {
                NumeroProveedora = "P-014",
                NombreCompleto = "Carolina Pérez",
                WhatsApp = "3534111111",
                Alias = "CARO.PEREZ.MP"
            });

            // Act & Assert (normaliza espacios y mayúsculas/minúsculas)
            var ex = await Assert.ThrowsAsync<ProveedoraDuplicadaException>(() =>
                _proveedoraServicio.CrearAsync(new CrearEditarProveedoraDto
                {
                    NumeroProveedora = "  p-014 ",
                    NombreCompleto = "Otra Persona",
                    WhatsApp = "3534222222",
                    Alias = "OTRA.ALIAS"
                }));

            Assert.Contains("Ya existe una proveedora registrada", ex.Message);
        }

        [Fact]
        public async Task ModificarAsync_ConNumeroDuplicadoDeOtraProveedora_LanzaProveedoraDuplicadaException()
        {
            // Arrange
            var p1 = await _proveedoraServicio.CrearAsync(new CrearEditarProveedoraDto
            {
                NumeroProveedora = "10",
                NombreCompleto = "Proveedora Diez",
                WhatsApp = "3534101010",
                Alias = "DIEZ.MP"
            });

            var p2 = await _proveedoraServicio.CrearAsync(new CrearEditarProveedoraDto
            {
                NumeroProveedora = "11",
                NombreCompleto = "Proveedora Once",
                WhatsApp = "3534111111",
                Alias = "ONCE.MP"
            });

            // Act & Assert
            await Assert.ThrowsAsync<ProveedoraDuplicadaException>(() =>
                _proveedoraServicio.ModificarAsync(p2.Id, new CrearEditarProveedoraDto
                {
                    NumeroProveedora = "10",
                    NombreCompleto = "Proveedora Once Editada",
                    WhatsApp = "3534111111",
                    Alias = "ONCE.MP"
                }));

            // Editar manteniendo su propio número sí debe permitirse
            var editada = await _proveedoraServicio.ModificarAsync(p1.Id, new CrearEditarProveedoraDto
            {
                NumeroProveedora = "10",
                NombreCompleto = "Proveedora Diez Actualizada",
                WhatsApp = "3534101010",
                Alias = "DIEZ.NUEVO.MP"
            });

            Assert.Equal("Proveedora Diez Actualizada", editada.NombreCompleto);
            Assert.Equal("DIEZ.NUEVO.MP", editada.Alias);
        }

        [Fact]
        public async Task ListarAsync_DevuelveConteosDePrendasDisponiblesYDevueltas()
        {
            // Arrange
            var cat = await CrearCategoriaAsync("Abrigos", "Abrigos", 50m);
            var prov = await _proveedoraServicio.CrearAsync(new CrearEditarProveedoraDto
            {
                NumeroProveedora = "33",
                NombreCompleto = "Lucía Díaz",
                WhatsApp = "3534333333",
                Alias = "LUCIA.DIAZ"
            });

            await CrearProductoAsync(cat.Id, "Campera 1", 8000m, stockDisponible: 1, activo: true, estado: EstadoPrenda.ComoNueva, proveedoraId: prov.Id, porcentajeConsignante: 50m);
            await CrearProductoAsync(cat.Id, "Buzo Devuelto", 5000m, stockDisponible: 0, activo: false, estado: EstadoPrenda.Devuelta, proveedoraId: prov.Id, porcentajeConsignante: 50m);

            // Act
            var lista = await _proveedoraServicio.ListarAsync(busqueda: "33");

            // Assert
            var item = Assert.Single(lista);
            Assert.Equal(1, item.CantidadPrendasDisponibles);
            Assert.Equal(1, item.CantidadPrendasDevueltas);
            Assert.Equal(2, item.CantidadPrendasTotal);
        }
    }
}
