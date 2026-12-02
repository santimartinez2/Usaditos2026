using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Usaditos2026.BD.Datos;
using Usaditos2026.BD.Datos.Entity;
using Usaditos2026.Repositorio.Interfaces;
using Usaditos2026.Shared.Constantes;

namespace Usaditos2026.Repositorio
{
    public class ProveedoraRepositorio : IProveedoraRepositorio
    {
        private readonly AppDbContext _context;

        public ProveedoraRepositorio(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Proveedora>> ListarAsync(string? busqueda = null, bool? soloActivas = null)
        {
            IQueryable<Proveedora> query = _context.Proveedoras.AsNoTracking();

            if (soloActivas == true)
                query = query.Where(p => p.Activa);
            else if (soloActivas == false)
                query = query.Where(p => !p.Activa);

            if (!string.IsNullOrWhiteSpace(busqueda))
            {
                var q = busqueda.Trim().ToLower();
                query = query.Where(p =>
                    p.NumeroProveedora.ToLower().Contains(q) ||
                    p.NombreCompleto.ToLower().Contains(q) ||
                    p.Alias.ToLower().Contains(q));
            }

            return await query
                .OrderByDescending(p => p.Activa)
                .ThenBy(p => p.NumeroProveedora)
                .ToListAsync();
        }

        public async Task<Proveedora?> ObtenerPorIdAsync(int id)
        {
            return await _context.Proveedoras.FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<Proveedora?> ObtenerPorNumeroAsync(string numeroProveedora)
        {
            var numeroNormalizado = numeroProveedora.Trim().ToLower();

            return await _context.Proveedoras
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.NumeroProveedora.ToLower() == numeroNormalizado);
        }

        public async Task<Dictionary<int, (int Disponibles, int Vendidas, int Devueltas, int Total)>> ObtenerConteosPrendasAsync(
            IReadOnlyCollection<int> proveedoraIds)
        {
            var resultado = new Dictionary<int, (int Disponibles, int Vendidas, int Devueltas, int Total)>();
            if (proveedoraIds.Count == 0)
                return resultado;

            var productos = await _context.Productos
                .AsNoTracking()
                .Where(p => p.ProveedoraId.HasValue && proveedoraIds.Contains(p.ProveedoraId.Value))
                .Select(p => new
                {
                    ProveedoraId = p.ProveedoraId!.Value,
                    p.Activo,
                    p.StockDisponible,
                    p.Estado
                })
                .ToListAsync();

            var vendidasPorProveedora = await _context.ItemsPedido
                .AsNoTracking()
                .Where(i => i.Producto.ProveedoraId.HasValue
                    && proveedoraIds.Contains(i.Producto.ProveedoraId.Value)
                    && i.Pedido.Estado != PedidoConstantes.EstadoCancelado)
                .GroupBy(i => i.Producto.ProveedoraId!.Value)
                .Select(g => new
                {
                    ProveedoraId = g.Key,
                    CantidadVendida = g.Sum(x => x.Cantidad)
                })
                .ToDictionaryAsync(x => x.ProveedoraId, x => x.CantidadVendida);

            foreach (var id in proveedoraIds)
            {
                var lista = productos.Where(p => p.ProveedoraId == id).ToList();
                var disponibles = lista.Count(p => p.Activo && p.StockDisponible > 0 && p.Estado != EstadoPrenda.Devuelta);
                var devueltas = lista.Count(p => p.Estado == EstadoPrenda.Devuelta);
                var vendidas = vendidasPorProveedora.TryGetValue(id, out var v) ? v : 0;
                resultado[id] = (disponibles, vendidas, devueltas, lista.Count);
            }

            return resultado;
        }

        public async Task AgregarAsync(Proveedora proveedora)
        {
            await _context.Proveedoras.AddAsync(proveedora);
        }

        public async Task GuardarCambiosAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
