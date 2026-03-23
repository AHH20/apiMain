using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using AbarrotesRS.DTO;
using AbarrotesRS.Services.Interface;

namespace AbarrotesRS.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UnidadVentaController : ControllerBase
    {
        private readonly IUnidadVentaService _service;

        // Inyección del servicio de Unidad de Venta
        public UnidadVentaController(IUnidadVentaService service)
        {
            _service = service;
        }

        // GET: api/UnidadVenta
        [HttpGet]
        public async Task<IActionResult> GetUnidadesVenta()
        {
            try
            {
                var unidades = await _service.ListarUnidadesVentaAsync();

                if (unidades == null || !unidades.Any())
                {
                    return Ok(new { Mensaje = "No se encontraron unidades de venta registradas." });
                }

                return Ok(unidades);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Mensaje = "Ocurrió un error al obtener las unidades de venta.", Error = ex.Message });
            }
        }

        // GET: api/UnidadVenta/getUnidadVenta/{claveUnidadVenta}
        [HttpGet("getUnidadVenta/{claveUnidadVenta}")]
        public async Task<IActionResult> GetUnidadVentaById(string claveUnidadVenta)
        {
            try
            {
                var unidad = await _service.ObtenerPorIdAsync(claveUnidadVenta);
                if (unidad == null)
                    return NotFound(new { Mensaje = $"No se encontró la unidad de venta con clave '{claveUnidadVenta}'." });

                return Ok(unidad);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { Mensaje = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Mensaje = ex.Message });
            }
        }

        // POST: api/UnidadVenta
        [HttpPost]
        public async Task<IActionResult> CrearUnidadVenta([FromBody] UnidadVentaDTO dto)
        {
            try
            {
                var nuevaUnidad = await _service.RegistrarUnidadVentaAsync(dto);
                return Ok(new { Mensaje = "Unidad de venta creada exitosamente.", Datos = nuevaUnidad });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { Mensaje = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    mensaje = "Error al guardar la unidad de venta en la base de datos.",
                    detalles = ex.Message
                });
            }
        }

        // PUT: api/UnidadVenta/putUnidadVenta/{claveUnidadVenta}
        [HttpPut("putUnidadVenta/{claveUnidadVenta}")]
        public async Task<IActionResult> ActualizarUnidadVenta(string claveUnidadVenta, [FromBody] UnidadVentaDTO dto)
        {
            try
            {
                await _service.ActualizarUnidadVentaAsync(claveUnidadVenta, dto);
                return Ok(new { Mensaje = "Unidad de venta actualizada correctamente" });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new
                {
                    Error = "Validación de datos",
                    Detalle = ex.Message
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Mensaje = ex.Message });
            }
        }

        // DELETE: api/UnidadVenta/deleteUnidadVenta/{claveUnidadVenta}
        [HttpDelete("deleteUnidadVenta/{claveUnidadVenta}")]
        public async Task<IActionResult> EliminarUnidadVenta(string claveUnidadVenta)
        {
            try
            {
                await _service.EliminarUnidadVentaAsync(claveUnidadVenta);
                return Ok(new { Mensaje = "Unidad de venta eliminada correctamente" });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { Mensaje = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Mensaje = ex.Message });
            }
        }
    }
}