using Microsoft.AspNetCore.Mvc;
using AbarrotesRS.DTO;
using AbarrotesRS.Models;
using AbarrotesRS.Services.Interface;

namespace AbarrotesRS.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PedidoController : ControllerBase
    {
        private readonly IPedidoService _pedidoService;

        public PedidoController(IPedidoService pedidoService)
        {
            _pedidoService = pedidoService;
        }

        // GET: api/pedido
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var pedidos = await _pedidoService.GetAllAsync();
                if (pedidos == null || !pedidos.Any())
                    return Ok(new List<PedidoDTO>());
                return Ok(pedidos);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = "Error al obtener pedidos.", detalle = ex.Message });
            }
        }

        /* [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var pedidos = await _pedidoService.GetAllAsync();

            if (pedidos == null || !pedidos.Any())
            {
                
                return NotFound("No se encontraron pedidos en el sistema.");
                
            }

            return Ok(pedidos);
        } */

        // GET: api/pedido/{clave}
        [HttpGet("ConsultarPedido/{clavePedido}")]
        public async Task<IActionResult> GetById(string clavePedido)
        {
            var pedido = await _pedidoService.GetByIdAsync(clavePedido);
            if (pedido == null)
                return NotFound($"No se encontró el pedido con clave {clavePedido}");

            return Ok(pedido);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] PedidoDTO pedido)
        {
            try
            {
                var entity = await _pedidoService.CreateAsync(pedido);
                return Ok(new
                {
                    Mensaje = "Pedido registrado exitosamente.",
                    Datos = entity
                });
            }
            catch (Npgsql.PostgresException ex)
            {
                return BadRequest(new { error = ex.MessageText, codigo = ex.SqlState });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = "Ocurrió un error interno en el servidor.", detalle = ex.Message });
            }
        }

        // PUT: api/pedido/{clave}
        [HttpPut("actualizarPedido/{clavePedido}")]
        public async Task<IActionResult> Update(string clavePedido, [FromBody] PedidoDTO pedido)
        {
            await _pedidoService.UpdateAsync(clavePedido, pedido);
            return NoContent(); // Solo confirmación, sin retornar entidad
        }

        // DELETE: api/pedido/{clave}
        [HttpDelete("eliminarPedido/{clavePedido}")]
        public async Task<IActionResult> Delete(string clavePedido)
        {
            await _pedidoService.DeleteAsync(clavePedido);
            return NoContent(); // Solo confirmación, sin retornar entidad
        }
    }
}
