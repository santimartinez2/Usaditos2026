using System.ComponentModel.DataAnnotations;
using Usaditos2026.Shared.Constantes;

namespace Usaditos2026.Shared.DTOs
{
    public class ModificarCategoriaRequest
    {
        [Required(ErrorMessage = "El nombre es obligatorio.")]
        public string Nombre { get; set; } = string.Empty;

        public string Descripcion { get; set; } = string.Empty;

        [Range(0, 100, ErrorMessage = "El porcentaje de consignación debe estar entre 0 y 100.")]
        public decimal PorcentajeConsignante { get; set; } = ConsignacionConstantes.PorcentajeIndumentaria;
    }
}
