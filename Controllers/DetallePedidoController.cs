using AbarrotesRS.DTO;
using AbarrotesRS.Services.Interface;
using Microsoft.AspNetCore.Mvc;

namespace AbarrotesRS.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DetallePedidoController : ControllerBase
    {
        private readonly IDetallePedidoService _service;

        public DetallePedidoController(IDetallePedidoService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var detalles = await _service.GetAllDetailsAsync();

            // Validamos si la lista es nula o no contiene elementos
            if (detalles == null || !detalles.Any())
            {
                return Ok(new { mensaje = "No se encontraron registros de detalles de pedidos en la base de datos." });
            }

            return Ok(detalles);
        }

        // Ruta elegante: api/DetallePedido/pedido/PED-01/producto/PROD-100
        [HttpGet("consultarpedido/{clavePedido}/producto/{claveProducto}")]
        public async Task<IActionResult> GetById(string clavePedido, string claveProducto)
        {
            var detalle = await _service.GetDetailByIdAsync(clavePedido, claveProducto);
            if (detalle == null) return NotFound($"No se encontró el detalle para el pedido {clavePedido} y producto {claveProducto}");

            return Ok(detalle);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] DetallePedidoCreateDTO detalleDto)
        {
            try
            {
                var resultado = await _service.CreateDetailAsync(detalleDto);
                // Usamos la misma estructura de ruta para el Location Header
                return CreatedAtAction(nameof(GetById),
                    new { clavePedido = resultado.ClavePedido, claveProducto = resultado.Claveproducto },
                    resultado);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                // Captura errores del Procedimiento Almacenado de Postgres
                return StatusCode(500, $"Error en Base de Datos: {ex.Message}");
            }
        }

        // Ruta elegante para actualizar
        [HttpPut("pedido/{clavePedido}/producto/{claveProducto}")]
        public async Task<IActionResult> Update(string clavePedido, string claveProducto, [FromBody] DetallePedidoDTO detalleDto)
        {
            try
            {
                var actualizado = await _service.UpdateDetailAsync(clavePedido, claveProducto, detalleDto);
                if (!actualizado) return NotFound("Registro no encontrado.");

                return NoContent();
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // Ruta elegante para eliminar
        [HttpDelete("pedido/{clavePedido}/producto/{claveProducto}")]
        public async Task<IActionResult> Delete(string clavePedido, string claveProducto)
        {
            var eliminado = await _service.DeleteDetailAsync(clavePedido, claveProducto);
            if (!eliminado) return NotFound("El registro no existe.");

            return NoContent();
        }
    }
}