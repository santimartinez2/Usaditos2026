using System.Collections.Generic;
using System.Threading.Tasks;
using Usaditos2026.BD.Datos.Entity;

namespace Usaditos2026.Repositorio.Interfaces
{
    public interface IProveedoraRepositorio
    {
        Task<List<Proveedora>> ListarAsync(string? busqueda = null, bool? soloActivas = null);
        Task<Proveedora?> ObtenerPorIdAsync(int id);
        Task<Proveedora?> ObtenerPorNumeroAsync(string numeroProveedora);
        Task<Dictionary<int, (int Disponibles, int Vendidas, int Devueltas, int Total)>> ObtenerConteosPrendasAsync(
            IReadOnlyCollection<int> proveedoraIds);
        Task AgregarAsync(Proveedora proveedora);
        Task GuardarCambiosAsync();
    }
}
