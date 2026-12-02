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
    [Route("api/admin/proveedoras")]
    public class AdminProveedorasController : ControllerBase
    {
        private readonly IProveedoraServicio _proveedoraServicio;

        public AdminProveedorasController(IProveedoraServicio proveedoraServicio)
        {
            _proveedoraServicio = proveedoraServicio;
        }

        [HttpGet]
        public async Task<ActionResult<List<ProveedoraDto>>> Listar(
            [FromQuery] string? busqueda = null,
            [FromQuery] bool? soloActivas = null)
        {
            return Ok(await _proveedoraServicio.ListarAsync(busqueda, soloActivas));
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<ProveedoraDto>> Obtener(int id)
        {
            try
            {
                return Ok(await _proveedoraServicio.ObtenerPorIdAsync(id));
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { mensaje = ex.Message });
            }
        }

        [HttpPost]
        public async Task<ActionResult<ProveedoraDto>> Crear([FromBody] CrearEditarProveedoraDto dto)
        {
            try
            {
                var creada = await _proveedoraServicio.CrearAsync(dto);
                return CreatedAtAction(nameof(Obtener), new { id = creada.Id }, creada);
            }
            catch (ProveedoraDuplicadaException ex)
            {
                return Conflict(new { mensaje = ex.Message });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { mensaje = ex.Message });
            }
        }

        [HttpPut("{id:int}")]
        public async Task<ActionResult<ProveedoraDto>> Modificar(int id, [FromBody] CrearEditarProveedoraDto dto)
        {
            try
            {
                return Ok(await _proveedoraServicio.ModificarAsync(id, dto));
            }
            catch (ProveedoraDuplicadaException ex)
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

        [HttpPost("{id:int}/activar")]
        public async Task<ActionResult<ProveedoraDto>> Activar(int id)
        {
            try
            {
                return Ok(await _proveedoraServicio.CambiarEstadoActivaAsync(id, true));
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { mensaje = ex.Message });
            }
        }

        [HttpPost("{id:int}/desactivar")]
        public async Task<ActionResult<ProveedoraDto>> Desactivar(int id)
        {
            try
            {
                return Ok(await _proveedoraServicio.CambiarEstadoActivaAsync(id, false));
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { mensaje = ex.Message });
            }
        }
    }
}
