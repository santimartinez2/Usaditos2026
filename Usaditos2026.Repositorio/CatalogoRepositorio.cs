using System.Globalization;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Usaditos2026.BD.Datos;
using Usaditos2026.BD.Datos.Entity;
using Usaditos2026.Repositorio.Interfaces;
using Usaditos2026.Shared.Constantes;
using Usaditos2026.Shared.DTOs;

namespace Usaditos2026.Repositorio
{
    public class CatalogoRepositorio : ICatalogoRepositorio
    {
        private readonly AppDbContext _context;

        public CatalogoRepositorio(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Producto>> ListarProductosActivosAsync()
        {
            return await _context.Productos
                .AsNoTracking()
                .Include(p => p.Categoria)
                .Where(p => p.Activo && p.Estado != EstadoPrenda.Devuelta)
                .OrderBy(p => p.Nombre)
                .ToListAsync();
        }

        public async Task<List<(int Id, string? ImagenUrl)>> ObtenerImagenesAsync(IReadOnlyCollection<int> productoIds)
        {
            var datos = await _context.Productos
                .AsNoTracking()
                .Where(p => productoIds.Contains(p.Id))
                .Select(p => new { p.Id, p.ImagenUrl })
                .ToListAsync();

            return datos.Select(x => (x.Id, x.ImagenUrl)).ToList();
        }

        public async Task<Producto?> ObtenerProductoActivoAsync(int id)
        {
            return await _context.Productos
                .AsNoTracking()
                .Include(p => p.Categoria)
                .FirstOrDefaultAsync(p => p.Activo && p.Estado != EstadoPrenda.Devuelta && p.Id == id);
        }

        public async Task<List<Producto>> ListarRelacionadosAsync(int id, int categoriaId, int cantidad)
        {
            return await _context.Productos
                .AsNoTracking()
                .Include(p => p.Categoria)
                .Where(p => p.Activo && p.Estado != EstadoPrenda.Devuelta && p.StockDisponible > 0 && p.CategoriaId == categoriaId && p.Id != id)
                .OrderByDescending(p => p.FechaAlta)
                .ThenByDescending(p => p.Id)
                .Take(cantidad)
                .ToListAsync();
        }

        public async Task<(List<Producto> Productos, int Total)> BuscarAsync(CatalogoFiltrosDto filtros)
        {
            IQueryable<Producto> query = _context.Productos
                .AsNoTracking()
                .Include(p => p.Categoria)
                .Where(p => p.Activo && p.Estado != EstadoPrenda.Devuelta);

            if (filtros.CategoriaId.HasValue)
                query = query.Where(p => p.CategoriaId == filtros.CategoriaId.Value);

            if (!string.IsNullOrWhiteSpace(filtros.Talle))
            {
                var talle = filtros.Talle.Trim();
                query = query.Where(p => p.Talle == talle);
            }

            if (filtros.Estado.HasValue)
                query = query.Where(p => p.Estado == filtros.Estado.Value);

            if (filtros.SoloDisponibles)
                query = query.Where(p => p.StockDisponible > 0);

            if (!string.IsNullOrWhiteSpace(filtros.Texto))
            {
                var texto = filtros.Texto.Trim();

                if (_context.Database.IsSqlServer())
                {
                    // Colación insensible a mayúsculas/minúsculas y acentos en SQL Server
                    const string colacion = "Latin1_General_CI_AI";
                    query = query.Where(p =>
                        EF.Functions.Collate(p.Nombre, colacion).Contains(texto) ||
                        (p.Descripcion != null && EF.Functions.Collate(p.Descripcion, colacion).Contains(texto)) ||
                        (p.Categoria != null && EF.Functions.Collate(p.Categoria.Nombre, colacion).Contains(texto)) ||
                        EF.Functions.Collate(p.Talle, colacion).Contains(texto) ||
                        (p.Observaciones != null && EF.Functions.Collate(p.Observaciones, colacion).Contains(texto)));
                }
                else
                {
                    // Fallback para proveedores sin colación SQL (ej. InMemory en tests)
                    var textoNormalizado = NormalizarTextoBusqueda(texto);
                    var candidatos = await AplicarOrden(query, filtros.Orden).ToListAsync();
                    var filtrados = candidatos
                        .Where(p => CoincideTextoBusqueda(p, textoNormalizado))
                        .ToList();

                    var totalFiltrados = filtrados.Count;
                    var paginaFiltrada = filtrados
                        .Skip((filtros.Page - 1) * filtros.PageSize)
                        .Take(filtros.PageSize)
                        .ToList();

                    return (paginaFiltrada, totalFiltrados);
                }
            }

            var total = await query.CountAsync();

            query = AplicarOrden(query, filtros.Orden);

            var productos = await query
                .Skip((filtros.Page - 1) * filtros.PageSize)
                .Take(filtros.PageSize)
                .ToListAsync();

            return (productos, total);
        }

        private static IQueryable<Producto> AplicarOrden(IQueryable<Producto> query, OrdenCatalogo orden)
        {
            return orden switch
            {
                OrdenCatalogo.PrecioMenor => query
                    .OrderBy(p => p.Precio)
                    .ThenByDescending(p => p.FechaAlta)
                    .ThenByDescending(p => p.Id),
                OrdenCatalogo.PrecioMayor => query
                    .OrderByDescending(p => p.Precio)
                    .ThenByDescending(p => p.FechaAlta)
                    .ThenByDescending(p => p.Id),
                _ => query
                    .OrderByDescending(p => p.FechaAlta)
                    .ThenByDescending(p => p.Id)
            };
        }

        private static string NormalizarTextoBusqueda(string? valor)
        {
            if (string.IsNullOrWhiteSpace(valor))
                return string.Empty;

            var descompuesto = valor.Trim().Normalize(NormalizationForm.FormD);
            var sb = new StringBuilder(descompuesto.Length);

            foreach (var c in descompuesto)
            {
                if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark)
                    sb.Append(char.ToLowerInvariant(c));
            }

            return sb.ToString().Normalize(NormalizationForm.FormC);
        }

        private static bool CoincideTextoBusqueda(Producto producto, string textoNormalizado)
        {
            return NormalizarTextoBusqueda(producto.Nombre).Contains(textoNormalizado, StringComparison.Ordinal) ||
                   NormalizarTextoBusqueda(producto.Descripcion).Contains(textoNormalizado, StringComparison.Ordinal) ||
                   NormalizarTextoBusqueda(producto.Categoria?.Nombre).Contains(textoNormalizado, StringComparison.Ordinal) ||
                   NormalizarTextoBusqueda(producto.Talle).Contains(textoNormalizado, StringComparison.Ordinal) ||
                   NormalizarTextoBusqueda(producto.Observaciones).Contains(textoNormalizado, StringComparison.Ordinal);
        }

        public async Task<List<(Categoria Categoria, int Cantidad)>> ListarCategoriasConCantidadAsync()
        {
            var datos = await _context.Categorias
                .AsNoTracking()
                .GroupJoin(
                    _context.Productos.Where(p => p.Activo && p.Estado != EstadoPrenda.Devuelta),
                    categoria => categoria.Id,
                    producto => producto.CategoriaId,
                    (categoria, productos) => new
                    {
                        Categoria = categoria,
                        Cantidad = productos.Count()
                    })
                .OrderBy(x => x.Categoria.Nombre)
                .ToListAsync();

            return datos.Select(x => (x.Categoria, x.Cantidad)).ToList();
        }

        public async Task<List<(string Talle, int Cantidad)>> ListarTallesConCantidadAsync()
        {
            var datos = await _context.Productos
                .AsNoTracking()
                .Where(p => p.Activo && p.Estado != EstadoPrenda.Devuelta)
                .GroupBy(p => p.Talle)
                .Select(grupo => new
                {
                    Talle = grupo.Key,
                    Cantidad = grupo.Count()
                })
                .ToListAsync();

            return datos.Select(x => (x.Talle, x.Cantidad)).ToList();
        }

        public async Task<List<(EstadoPrenda Estado, int Cantidad)>> ListarEstadosConCantidadAsync()
        {
            var datos = await _context.Productos
                .AsNoTracking()
                .Where(p => p.Activo && p.Estado != EstadoPrenda.Devuelta)
                .GroupBy(p => p.Estado)
                .Select(grupo => new
                {
                    Estado = grupo.Key,
                    Cantidad = grupo.Count()
                })
                .ToListAsync();

            return datos.Select(x => (x.Estado, x.Cantidad)).ToList();
        }
    }
}
