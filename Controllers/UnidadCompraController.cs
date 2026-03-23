using AbarrotesRS.DTO;
using AbarrotesRS.Services.Interface;
using Microsoft.AspNetCore.Mvc;

namespace AbarrotesRS.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UnidadCompraController : ControllerBase
    {
        private readonly IUnidadCompraService _service;

        public UnidadCompraController(IUnidadCompraService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var unidades = await _service.ObtenerTodasAsync();
            return Ok(unidades);
        }

        [HttpGet("consultarUnidadCompra/{ClaveUnidadCompra}")]
        public async Task<IActionResult> GetById(string ClaveUnidadCompra)
        {
            var unidad = await _service.ObtenerPorClaveAsync(ClaveUnidadCompra);
            if (unidad == null) return NotFound(new { message = $"La unidad {ClaveUnidadCompra} no existe." });

            return Ok(unidad);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] UnidadCompraDTO dto)
        {
            try
            {
                var nuevaUnidad = await _service.CrearUnidadAsync(dto);

                // Cuando todo sale bien, mandamos un anuncio de éxito
                return CreatedAtAction(nameof(GetById),
                    new { id = nuevaUnidad.claveUnidadCompra },
                    new
                    {
                        exito = true,
                        anuncio = "¡Unidad registrada con éxito!",
                        datos = nuevaUnidad
                    });
            }
            catch (Exception ex)
            {
                // Aquí capturamos tus RAISE EXCEPTION de Postgres
                // El mensaje que pusiste en el SP llegará aquí directamente
                return BadRequest(new
                {
                    exito = false,
                    anuncio = ex.Message
                });
            }
        }

        [HttpPut("acualizarUnidadCompra/{ClaveUnidadCompra}")]
        public async Task<IActionResult> Update(string ClaveUnidadCompra, [FromBody] UnidadCompraDTO dto)
        {
            try
            {
                await _service.ActualizarUnidadAsync(ClaveUnidadCompra, dto);
                return Ok(new { message = "Unidad actualizada correctamente." });
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        [HttpDelete("eliminarUnidadCompra/{ClaveUnidadCompra}")]
        public async Task<IActionResult> Delete(string ClaveUnidadCompra)
        {
            try
            {
                await _service.EliminarUnidadAsync(ClaveUnidadCompra);
                return Ok(new { message = $"Unidad {ClaveUnidadCompra} eliminada con éxito." });
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }
    }
}