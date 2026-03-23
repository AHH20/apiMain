using AbarrotesRS.DTO;
// using AbarrotesRS.DTOs;
using AbarrotesRS.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace AbarrotesRS.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DetalleEntregaController : ControllerBase
    {
        private readonly IDetalleEntregaService _service;

        public DetalleEntregaController(IDetalleEntregaService service)
        {
            _service = service;
        }

        // 1. GET: api/DetalleEntrega/entrega/{claveEntrega}
        [HttpGet("entrega/{claveEntrega}")]
        public async Task<IActionResult> GetByEntrega(string claveEntrega)
        {
            var detalles = await _service.GetDetallesByEntregaAsync(claveEntrega);

            if (detalles == null || !detalles.Any())
            {
                return NotFound(new { mensaje = $"No se encontraron productos registrados para la entrega: {claveEntrega}" });
            }

            return Ok(detalles);
        }

        // 2. POST: api/DetalleEntrega
        [HttpPost]
        public async Task<IActionResult> Post([FromBody] DetalleEntregaCreateDTO dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            try
            {
                await _service.CrearDetalleAsync(dto);
                return Ok(new { mensaje = "Detalle registrado exitosamente." });
            }
            catch (Exception ex)
            {
                // Aquí capturamos el RAISE EXCEPTION del SP (ej. Error de Compra Directa)
                return BadRequest(new { mensaje = "Error en la validación de negocio", detalle = ex.Message });
            }
        }

        // 3. PUT: api/DetalleEntrega/{cEntrega}/{cProveedor}/{cProducto}/{tDetalle}/{isExtra}
        [HttpPut("{cEntrega}/{cProveedor}/{cProducto}/{tDetalle}/{isExtra}")]
        public async Task<IActionResult> Put(
            string cEntrega, string cProveedor, string cProducto,
            string tDetalle, bool isExtra, [FromBody] DetalleEntregaUpdateDTO dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            try
            {
                await _service.ActualizarDetalleAsync(cEntrega, cProveedor, cProducto, tDetalle, isExtra, dto);
                return Ok(new { mensaje = "Registro actualizado correctamente." });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { mensaje = ex.Message });
            }
            catch (Exception ex)
            {
                return BadRequest(new { mensaje = "Error al actualizar", detalle = ex.Message });
            }
        }

        // 4. DELETE: api/DetalleEntrega/{cEntrega}/{cProveedor}/{cProducto}/{tDetalle}/{isExtra}
        [HttpDelete("{cEntrega}/{cProveedor}/{cProducto}/{tDetalle}/{isExtra}")]
        public async Task<IActionResult> Delete(
            string cEntrega, string cProveedor, string cProducto,
            string tDetalle, bool isExtra)
        {
            try
            {
                await _service.EliminarDetalleAsync(cEntrega, cProveedor, cProducto, tDetalle, isExtra);
                return Ok(new { mensaje = "Registro eliminado exitosamente." });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { mensaje = ex.Message });
            }
            catch (Exception ex)
            {
                return BadRequest(new { mensaje = "Error al eliminar", detalle = ex.Message });
            }
        }
    }
}