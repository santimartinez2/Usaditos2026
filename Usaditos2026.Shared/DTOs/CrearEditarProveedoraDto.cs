using System.ComponentModel.DataAnnotations;

namespace Usaditos2026.Shared.DTOs
{
    public class CrearEditarProveedoraDto
    {
        [Required(ErrorMessage = "El número de proveedora (etiqueta) es obligatorio.")]
        [StringLength(20, ErrorMessage = "El número de proveedora no puede superar los 20 caracteres.")]
        public string NumeroProveedora { get; set; } = string.Empty;

        [Required(ErrorMessage = "El nombre y apellido son obligatorios.")]
        [StringLength(120, ErrorMessage = "El nombre completo no puede superar los 120 caracteres.")]
        public string NombreCompleto { get; set; } = string.Empty;

        [Required(ErrorMessage = "El número de WhatsApp es obligatorio.")]
        [StringLength(30, ErrorMessage = "El WhatsApp no puede superar los 30 caracteres.")]
        public string WhatsApp { get; set; } = string.Empty;

        [Required(ErrorMessage = "El alias bancario es obligatorio.")]
        [StringLength(100, ErrorMessage = "El alias bancario no puede superar los 100 caracteres.")]
        public string Alias { get; set; } = string.Empty;

        [StringLength(500, ErrorMessage = "Las observaciones no pueden superar los 500 caracteres.")]
        public string? Observaciones { get; set; }

        public bool Activa { get; set; } = true;
    }
}
