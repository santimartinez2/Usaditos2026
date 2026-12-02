using System;

namespace Usaditos2026.Shared.DTOs
{
    public class ItemLiquidacionDto
    {
        public int ItemPedidoId { get; set; }
        public int PedidoId { get; set; }
        public DateTime FechaPedido { get; set; }
        public int ProductoId { get; set; }
        public string NombreProducto { get; set; } = string.Empty;
        public int Cantidad { get; set; }
        public decimal PrecioUnitario { get; set; }
        public decimal Subtotal => PrecioUnitario * Cantidad;
        public decimal PorcentajeConsignanteAplicado { get; set; }
        public decimal MontoProveedora { get; set; }
        public int? LiquidacionConsignacionId { get; set; }
        public bool EstaLiquidado => LiquidacionConsignacionId.HasValue;
    }
}
