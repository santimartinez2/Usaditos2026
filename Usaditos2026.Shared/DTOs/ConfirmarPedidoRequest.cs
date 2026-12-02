using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Usaditos2026.Shared.Constantes;

namespace Usaditos2026.Shared.DTOs
{
    public class ConfirmarPedidoRequest : IValidatableObject
    {
        [Required(ErrorMessage = "El teléfono de contacto es obligatorio.")]
        public string TelefonoContacto { get; set; } = string.Empty;

        public TipoEntrega? TipoEntrega { get; set; }

        public string? DireccionEnvio { get; set; }

        public MetodoPago? MetodoPago { get; set; }

        public string? NotaCliente { get; set; }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            // Regla de negocio: los envíos a domicilio solo admiten transferencia bancaria.
            if (TipoEntrega == Constantes.TipoEntrega.Envio && MetodoPago == Constantes.MetodoPago.Efectivo)
            {
                yield return new ValidationResult(
                    "Para envíos a domicilio el pago se realiza únicamente por transferencia bancaria.",
                    new[] { nameof(MetodoPago) });
            }
        }
    }
}
