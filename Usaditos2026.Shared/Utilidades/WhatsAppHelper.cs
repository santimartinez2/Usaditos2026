using System;
using System.Linq;

namespace Usaditos2026.Shared.Utilidades
{
    public static class WhatsAppHelper
    {
        /// <summary>
        /// Construye un enlace https://wa.me/... normalizando el número a dígitos (con prefijo 549 de Argentina si falta).
        /// </summary>
        public static string ConstruirEnlace(string? telefono, string? mensaje = null)
        {
            if (string.IsNullOrWhiteSpace(telefono))
                return string.Empty;

            var digitos = new string(telefono.Where(char.IsDigit).ToArray());
            if (string.IsNullOrEmpty(digitos))
                return string.Empty;

            // Si empieza con 0 (ej. 0353...) lo quitamos y agregamos prefijo argentino 549
            if (digitos.StartsWith("0"))
                digitos = "549" + digitos.TrimStart('0');
            else if (digitos.Length == 10)
                digitos = "549" + digitos;

            if (string.IsNullOrWhiteSpace(mensaje))
                return $"https://wa.me/{digitos}";

            return $"https://wa.me/{digitos}?text={Uri.EscapeDataString(mensaje)}";
        }
    }
}
