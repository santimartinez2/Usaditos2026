using System;
using System.Collections.Generic;

namespace Usaditos2026.Shared.DTOs
{
    public class ResumenLiquidacionProveedoraDto
    {
        public int ProveedoraId { get; set; }
        public string NumeroProveedora { get; set; } = string.Empty;
        public string NombreCompleto { get; set; } = string.Empty;
        public string WhatsApp { get; set; } = string.Empty;
        public string Alias { get; set; } = string.Empty;
        public int Anio { get; set; }
        public int Mes { get; set; }

        public int CantidadPrendasPendientes { get; set; }
        public decimal MontoPendiente { get; set; }

        public int CantidadPrendasLiquidadas { get; set; }
        public decimal MontoLiquidado { get; set; }

        public int CantidadPrendasTotal => CantidadPrendasPendientes + CantidadPrendasLiquidadas;
        public decimal MontoTotal => MontoPendiente + MontoLiquidado;

        public bool TienePendiente => MontoPendiente > 0 && CantidadPrendasPendientes > 0;
        public bool EstaLiquidado => !TienePendiente && MontoLiquidado > 0;

        public List<ItemLiquidacionDto> Items { get; set; } = new();
        public List<LiquidacionHistorialDto> LiquidacionesRegistradas { get; set; } = new();
    }
}
