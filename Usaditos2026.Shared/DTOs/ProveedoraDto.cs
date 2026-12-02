using System;

namespace Usaditos2026.Shared.DTOs
{
    public class ProveedoraDto
    {
        public int Id { get; set; }
        public string NumeroProveedora { get; set; } = string.Empty;
        public string NombreCompleto { get; set; } = string.Empty;
        public string WhatsApp { get; set; } = string.Empty;
        public string Alias { get; set; } = string.Empty;
        public string? Observaciones { get; set; }
        public bool Activa { get; set; }
        public DateTime FechaAlta { get; set; }

        // Resumen de prendas asociadas a la proveedora
        public int CantidadPrendasDisponibles { get; set; }
        public int CantidadPrendasVendidas { get; set; }
        public int CantidadPrendasDevueltas { get; set; }
        public int CantidadPrendasTotal { get; set; }
    }
}
