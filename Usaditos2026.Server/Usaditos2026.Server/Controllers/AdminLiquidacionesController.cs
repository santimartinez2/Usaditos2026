using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Usaditos2026.Servicios.Interfaces;
using Usaditos2026.Shared.Constantes;
using Usaditos2026.Shared.DTOs;
using Usaditos2026.Shared.Excepciones;

namespace Usaditos2026.Server.Controllers
{
    [ApiController]
    [Authorize(Policy = AutorizacionConstantes.PoliticaSoloAdmin)]
    [Route("api/admin/liquidaciones")]
    public class AdminLiquidacionesController : ControllerBase
    {
        private readonly ILiquidacionServicio _liquidacionServicio;

        public AdminLiquidacionesController(ILiquidacionServicio liquidacionServicio)
        {
            _liquidacionServicio = liquidacionServicio;
        }

        [HttpGet("resumen")]
        public async Task<ActionResult<List<ResumenLiquidacionProveedoraDto>>> ObtenerResumenMensual(
            [FromQuery] int anio,
            [FromQuery] int mes)
        {
            try
            {
                return Ok(await _liquidacionServicio.ObtenerResumenMensualAsync(anio, mes));
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { mensaje = ex.Message });
            }
        }

        [HttpPost("registrar")]
        public async Task<ActionResult<LiquidacionHistorialDto>> RegistrarPago([FromBody] RegistrarLiquidacionDto dto)
        {
            try
            {
                var liquidacion = await _liquidacionServicio.RegistrarPagoAsync(dto);
                return StatusCode(StatusCodes.Status201Created, liquidacion);
            }
            catch (LiquidacionInvalidaException ex)
            {
                return Conflict(new { mensaje = ex.Message });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { mensaje = ex.Message });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { mensaje = ex.Message });
            }
        }

        [HttpGet("historial")]
        public async Task<ActionResult<List<LiquidacionHistorialDto>>> ObtenerHistorial([FromQuery] int? proveedoraId = null)
        {
            try
            {
                return Ok(await _liquidacionServicio.ObtenerHistorialAsync(proveedoraId));
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { mensaje = ex.Message });
            }
        }
    }
}
