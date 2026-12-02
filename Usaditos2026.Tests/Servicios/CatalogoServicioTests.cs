using Microsoft.EntityFrameworkCore;
using Usaditos2026.BD.Datos;
using Usaditos2026.Repositorio;
using Usaditos2026.Servicios;
using Usaditos2026.Shared.Constantes;
using Usaditos2026.Shared.DTOs;
using Usaditos2026.Tests.Helpers;

namespace Usaditos2026.Tests.Servicios
{
    public class CatalogoServicioTests : TestBase
    {
        private readonly CatalogoServicio _catalogoServicio;

        public CatalogoServicioTests()
        {
            var repositorio = new CatalogoRepositorio(Context);
            _catalogoServicio = new CatalogoServicio(repositorio);
        }

        [Fact]
        public async Task BuscarProductosAsync_IgnoraMayusculasYAcentosEnNombreYDescripcion()
        {
            var catAbrigos = await CrearCategoriaAsync("Abrigos", "Camperas y buzos");
            var catPantalones = await CrearCategoriaAsync("Pantalones", "Jeans y joggers");

            var pantalon = await CrearProductoAsync(
                catPantalones.Id,
                nombre: "Pantalón Cargo Algodón",
                precio: 8500m,
                talle: "6");
            pantalon.Descripcion = "Cintura elástica muy cómoda";

            var campera = await CrearProductoAsync(
                catAbrigos.Id,
                nombre: "Campera Liviana",
                precio: 12000m,
                talle: "8");
            campera.Descripcion = "Ideal para media estación";

            await Context.SaveChangesAsync();

            var porNombreSinAcento = await _catalogoServicio.BuscarProductosAsync(new CatalogoFiltrosDto
            {
                Texto = "pantalon"
            });

            var porDescripcionSinAcento = await _catalogoServicio.BuscarProductosAsync(new CatalogoFiltrosDto
            {
                Texto = "ESTACION"
            });

            Assert.Single(porNombreSinAcento.Items);
            Assert.Equal("Pantalón Cargo Algodón", porNombreSinAcento.Items[0].Nombre);

            Assert.Single(porDescripcionSinAcento.Items);
            Assert.Equal("Campera Liviana", porDescripcionSinAcento.Items[0].Nombre);
        }

        [Fact]
        public async Task BuscarProductosAsync_FiltraPorNombreDeCategoria()
        {
            var catCalzado = await CrearCategoriaAsync("Calzado", "Zapatillas y botas");
            var catRemeras = await CrearCategoriaAsync("Remeras", "Manga corta");

            await CrearProductoAsync(catCalzado.Id, nombre: "Zapatillas Deportivas", precio: 9500m, talle: "Calzado 28");
            await CrearProductoAsync(catRemeras.Id, nombre: "Remera Estampada", precio: 4200m, talle: "6");

            var resultado = await _catalogoServicio.BuscarProductosAsync(new CatalogoFiltrosDto
            {
                Texto = "calzado"
            });

            Assert.Single(resultado.Items);
            Assert.Equal("Zapatillas Deportivas", resultado.Items[0].Nombre);
        }

        [Fact]
        public async Task BuscarProductosAsync_CombinaTextoConCategoriaTalleEstadoSoloDisponiblesYOrden()
        {
            var catAbrigos = await CrearCategoriaAsync("Abrigos", "Camperas y buzos");
            var catRemeras = await CrearCategoriaAsync("Remeras", "Remeras");

            // Coincide con todos los filtros (más cara)
            await CrearProductoAsync(
                catAbrigos.Id,
                nombre: "Campera Polar Azul",
                precio: 14000m,
                stockDisponible: 1,
                talle: "6",
                estado: EstadoPrenda.ComoNueva);

            // Coincide con todos los filtros (más barata)
            await CrearProductoAsync(
                catAbrigos.Id,
                nombre: "Campera Rompeviento",
                precio: 9000m,
                stockDisponible: 2,
                talle: "6",
                estado: EstadoPrenda.ComoNueva);

            // Sin stock -> excluida por SoloDisponibles
            await CrearProductoAsync(
                catAbrigos.Id,
                nombre: "Campera Sin Stock",
                precio: 5000m,
                stockDisponible: 0,
                talle: "6",
                estado: EstadoPrenda.ComoNueva);

            // Otro talle -> excluida por Talle
            await CrearProductoAsync(
                catAbrigos.Id,
                nombre: "Campera Talle 10",
                precio: 8000m,
                stockDisponible: 1,
                talle: "10",
                estado: EstadoPrenda.ComoNueva);

            // Otra categoría -> excluida por CategoriaId
            await CrearProductoAsync(
                catRemeras.Id,
                nombre: "Campera Remera Test",
                precio: 6000m,
                stockDisponible: 1,
                talle: "6",
                estado: EstadoPrenda.ComoNueva);

            // Inactiva -> siempre excluida
            await CrearProductoAsync(
                catAbrigos.Id,
                nombre: "Campera Inactiva",
                precio: 4000m,
                stockDisponible: 1,
                activo: false,
                talle: "6",
                estado: EstadoPrenda.ComoNueva);

            var resultado = await _catalogoServicio.BuscarProductosAsync(new CatalogoFiltrosDto
            {
                Texto = "campera",
                CategoriaId = catAbrigos.Id,
                Talle = "6",
                Estado = EstadoPrenda.ComoNueva,
                SoloDisponibles = true,
                Orden = OrdenCatalogo.PrecioMenor
            });

            Assert.Equal(2, resultado.Total);
            Assert.Equal(2, resultado.Items.Count);
            Assert.Equal("Campera Rompeviento", resultado.Items[0].Nombre);
            Assert.Equal("Campera Polar Azul", resultado.Items[1].Nombre);
        }

        [Fact]
        public void SqlServer_TraduceBusquedaConColacionSinAcentosSinErrores()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseSqlServer("Server=(localdb)\\mssqllocaldb;Database=Usaditos2026_TranslationTest;Trusted_Connection=True")
                .Options;

            using var sqlContext = new AppDbContext(options);
            const string colacion = "Latin1_General_CI_AI";
            var texto = "campera";

            var sql = sqlContext.Productos
                .AsNoTracking()
                .Include(p => p.Categoria)
                .Where(p => p.Activo && p.Estado != EstadoPrenda.Devuelta)
                .Where(p =>
                    EF.Functions.Collate(p.Nombre, colacion).Contains(texto) ||
                    (p.Descripcion != null && EF.Functions.Collate(p.Descripcion, colacion).Contains(texto)) ||
                    (p.Categoria != null && EF.Functions.Collate(p.Categoria.Nombre, colacion).Contains(texto)) ||
                    EF.Functions.Collate(p.Talle, colacion).Contains(texto) ||
                    (p.Observaciones != null && EF.Functions.Collate(p.Observaciones, colacion).Contains(texto)))
                .ToQueryString();

            Assert.Contains("COLLATE Latin1_General_CI_AI", sql);
        }
    }
}
