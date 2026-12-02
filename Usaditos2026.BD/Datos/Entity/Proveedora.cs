using System;
using System.Collections.Generic;

namespace Usaditos2026.BD.Datos.Entity
{
    public class Proveedora : EntityBase
    {
        public string NumeroProveedora { get; set; } = string.Empty;
        public string NombreCompleto { get; set; } = string.Empty;
        public string WhatsApp { get; set; } = string.Empty;
        public string Alias { get; set; } = string.Empty;
        public string? Observaciones { get; set; }
        public bool Activa { get; set; } = true;
        public DateTime FechaAlta { get; set; } = DateTime.UtcNow;

        public ICollection<Producto> Productos { get; set; } = new List<Producto>();
        public ICollection<LiquidacionConsignacion> Liquidaciones { get; set; } = new List<LiquidacionConsignacion>();
    }
}
