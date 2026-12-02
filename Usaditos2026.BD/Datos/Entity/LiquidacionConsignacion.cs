using System;
using System.Collections.Generic;

namespace Usaditos2026.BD.Datos.Entity
{
    public class LiquidacionConsignacion : EntityBase
    {
        public int ProveedoraId { get; set; }
        public Proveedora Proveedora { get; set; } = null!;
        public int Anio { get; set; }
        public int Mes { get; set; }
        public decimal MontoTotal { get; set; }
        public int CantidadPrendas { get; set; }
        public DateTime FechaPago { get; set; } = DateTime.UtcNow;
        public string? Observaciones { get; set; }

        public ICollection<ItemPedido> ItemsIncluidos { get; set; } = new List<ItemPedido>();
    }
}
