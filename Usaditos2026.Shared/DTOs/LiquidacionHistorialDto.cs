using System;

namespace Usaditos2026.Shared.DTOs
{
    public class LiquidacionHistorialDto
    {
        public int Id { get; set; }
        public int ProveedoraId { get; set; }
        public string NumeroProveedora { get; set; } = string.Empty;
        public string NombreProveedora { get; set; } = string.Empty;
        public string AliasProveedora { get; set; } = string.Empty;
        public string WhatsAppProveedora { get; set; } = string.Empty;
        public int Anio { get; set; }
        public int Mes { get; set; }
        public decimal MontoTotal { get; set; }
        public int CantidadPrendas { get; set; }
        public DateTime FechaPago { get; set; }
        public string? Observaciones { get; set; }
    }
}
