using AbarrotesRS.DTO;
using AbarrotesRS.Services.Interface;
using Microsoft.AspNetCore.Mvc;

namespace AbarrotesRS.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EntregaController : ControllerBase
    {
        private readonly IEntregaService _entregaService;

        public EntregaController(IEntregaService entregaService)
        {
            _entregaService = entregaService;
        }

        // 1. GET ALL: api/Entrega
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            Console.WriteLine("--> Solicitando lista de todas las entregas...");
            var entregas = await _entregaService.GetAllEntregasAsync();
            return Ok(entregas);
        }

        // 2. GET BY ID: api/Entrega/ENT-0001
        [HttpGet("consultarEntrega/{claveEntrega}")]
        public async Task<IActionResult> GetById(string claveEntrega)
        {
            Console.WriteLine($"--> Buscando entrega con clave: {claveEntrega}");
            var entrega = await _entregaService.GetEntregaByClaveAsync(claveEntrega);

            if (entrega == null)
            {
                Console.WriteLine($"-- [ADVERTENCIA]: No se encontró la entrega {claveEntrega}");
                return NotFound(new { mensaje = $"La entrega {claveEntrega} no existe." });
            }

            return Ok(entrega);
        }

        // 3. POST: api/Entrega
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] EntregaDTO entregaDto)
        {
            Console.WriteLine("--> Intentando registrar una nueva entrega...");
            try
            {
                var nuevaEntrega = await _entregaService.CreateEntregaAsync(entregaDto);
                Console.WriteLine($"-- [ÉXITO]: Entrega creada con clave {nuevaEntrega.claveEntrega}");

                return CreatedAtAction(nameof(GetById),
                    new { claveEntrega = nuevaEntrega.claveEntrega }, nuevaEntrega);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"-- [ERROR]: Falló la creación. Motivo: {ex.Message}");
                return BadRequest(new { error = ex.Message });
            }
        }

        // 4. PUT: api/Entrega/ENT-0001
        [HttpPut("actualizarEntrega/{claveEntrega}")]
        public async Task<IActionResult> Update(string claveEntrega, [FromBody] EntregaDTO entregaDto)
        {
            Console.WriteLine($"--> Iniciando actualización de la entrega: {claveEntrega}");

            var actualizado = await _entregaService.UpdateEntregaAsync(claveEntrega, entregaDto);

            if (!actualizado)
            {
                Console.WriteLine($"-- [ERROR]: No se pudo actualizar {claveEntrega} (Posiblemente no existe)");
                return NotFound(new { mensaje = "No se pudo actualizar la entrega." });
            }

            Console.WriteLine($"-- [ÉXITO]: Entrega {claveEntrega} actualizada correctamente.");
            return Ok(new { mensaje = "Entrega actualizada con éxito." });
        }

        // 5. DELETE: api/Entrega/ENT-0001
        [HttpDelete("eliminarEntrega/{claveEntrega}")]
        public async Task<IActionResult> Delete(string claveEntrega)
        {
            Console.WriteLine($"--> Solicitando eliminación de la entrega: {claveEntrega}");

            var eliminado = await _entregaService.DeleteEntregaAsync(claveEntrega);

            if (!eliminado)
            {
                Console.WriteLine($"-- [ERROR]: No se encontró la entrega {claveEntrega} para eliminar.");
                return NotFound();
            }

            Console.WriteLine($"-- [ÉXITO]: Entrega {claveEntrega} eliminada del sistema.");
            return NoContent();
        }
    }
}