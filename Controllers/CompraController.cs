using AbarrotesRS.DTO;
using AbarrotesRS.Services.Interface;
using Microsoft.AspNetCore.Mvc;

namespace AbarrotesRS.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CompraController : ControllerBase
    {
        private readonly ICompraService _service;

        public CompraController(ICompraService service)
        {
            _service = service;
        }

        // GET: api/Compras
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var compras = await _service.ListarComprasAsync();

            // Si la lista está vacía, devolvemos 204 (No Content) o 200 con lista vacía
            if (compras == null || !compras.Any())
                return Ok(new { message = "No hay registros de compras actualmente.", data = compras });

            return Ok(compras);
        }

        // GET: api/Compras/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(string id)
        {
            var compra = await _service.ObtenerPorIdAsync(id);

            if (compra == null)
                return NotFound(new { message = $"La compra con clave {id} no existe." });

            return Ok(compra);
        }

        // POST: api/Compras
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CompraCreateDTO dto)
        {
            if (dto == null)
                return BadRequest(new { message = "Los datos de la compra son requeridos." });

            try
            {
                var resultado = await _service.RegistrarCompraAsync(dto);

                if (resultado)
                {
                    // Como el SP genera la clave internamente y no la devuelve directamente, 
                    // devolvemos un 201 con un mensaje de éxito.
                    return StatusCode(201, new { message = "Compra registrada exitosamente mediante proceso almacenado." });
                }

                return BadRequest(new { message = "No se pudo registrar la compra. Verifique los datos." });
            }
            catch (Exception ex)
            {
                // Aquí atrapamos los RAISE EXCEPTION de Postgres y las validaciones del Service
                return BadRequest(new { message = "Error al registrar: " + ex.Message });
            }
        }

        // DELETE: api/Compras/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(string id)
        {
            try
            {
                var existe = await _service.ObtenerPorIdAsync(id);
                if (existe == null)
                    return NotFound(new { message = $"No se encontró la compra {id} para eliminar." });

                await _service.EliminarCompraAsync(id);
                return Ok(new { message = $"Compra {id} eliminada correctamente." });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = "Error al eliminar: " + ex.Message });
            }
        }
    }
}