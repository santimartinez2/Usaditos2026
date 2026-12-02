using System.ComponentModel.DataAnnotations;

namespace Usaditos2026.Shared.DTOs
{
    public class RegistrarLiquidacionDto
    {
        [Range(1, int.MaxValue, ErrorMessage = "La proveedora es obligatoria.")]
        public int ProveedoraId { get; set; }

        [Range(2020, 2100, ErrorMessage = "El año debe ser válido.")]
        public int Anio { get; set; }

        [Range(1, 12, ErrorMessage = "El mes debe estar entre 1 y 12.")]
        public int Mes { get; set; }

        [StringLength(500, ErrorMessage = "Las observaciones no pueden superar los 500 caracteres.")]
        public string? Observaciones { get; set; }
    }
}
