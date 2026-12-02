using System;

namespace Usaditos2026.Shared.DTOs
{
    public class ProductoAdminDto
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Descripcion { get; set; } = string.Empty;
        public decimal Precio { get; set; }
        public int StockDisponible { get; set; }
        public bool Activo { get; set; }
        public int CategoriaId { get; set; }
        public string? ImagenUrl { get; set; }
        public string Talle { get; set; } = string.Empty;
        public string Estado { get; set; } = string.Empty;
        public string EstadoTexto { get; set; } = string.Empty;
        public string? Observaciones { get; set; }
        public DateTime FechaAlta { get; set; }
        public string NombreCategoria { get; set; } = string.Empty;
        public int? ProveedoraId { get; set; }
        public string? NumeroProveedora { get; set; }
        public string? NombreProveedora { get; set; }
        public decimal? PorcentajeConsignante { get; set; }
        public byte[] RowVersion { get; set; } = Array.Empty<byte>();
    }
}
