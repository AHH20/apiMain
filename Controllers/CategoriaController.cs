using AbarrotesRS.DTO;
using AbarrotesRS.Services.Interface;
using Microsoft.AspNetCore.Mvc;

namespace AbarrotesRS.Controllers
{
    [ApiController]
    [Route("api/[controller]")] // Ruta base: api/Categoria
    public class CategoriaController : ControllerBase
    {
        private readonly ICategoriaService _service;

        public CategoriaController(ICategoriaService service)
        {
            _service = service;
        }

        // GET: api/Categoria
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var categorias = await _service.ListarCategoriasAsync();
            return Ok(categorias);
        }

        // GET: api/Categoria/{clave}
        [HttpGet("{claveCategoria}")]
        public async Task<IActionResult> GetById(string claveCategoria)
        {
            var categoria = await _service.ObtenerPorIdAsync(claveCategoria);
            if (categoria == null) return NotFound($"No se encontró la categoría con clave: {claveCategoria}");

            return Ok(categoria);
        }

        // POST: api/Categoria
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CategoriaDTO dto)
        {
            try
            {
                var resultado = await _service.RegistrarCategoriaAsync(dto);
                // Retorna 201 Created
                return CreatedAtAction(nameof(GetById), new { claveCategoria = dto.nombre },
                  new { mensaje = "Categoría registrada correctamente" });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { mensaje = ex.Message });
            }
        }

        // PUT: api/Categoria/actualizarCategoria/{clave}
        [HttpPut("actualizarCategoria/{claveCategoria}")]
        public async Task<IActionResult> Update(string claveCategoria, [FromBody] CategoriaDTO dto)
        {
            try
            {
                await _service.ActualizarCategoriaAsync(claveCategoria, dto);
                return NoContent(); // 204 Exitoso pero sin contenido en el cuerpo
            }
            catch (ArgumentException ex)
            {
                // Captura las validaciones de "No nulo ni vacío" del Service
                return BadRequest(new { mensaje = "Error de validación", detalle = ex.Message });
            }
            catch (Exception ex)
            {
                // Captura errores de base de datos o procedimientos
                return StatusCode(500, new { mensaje = "Error interno", detalle = ex.Message });
            }
        }

        // DELETE: api/Categoria/{clave}
        [HttpDelete("{claveCategoria}")]
        public async Task<IActionResult> Delete(string claveCategoria)
        {
            try
            {
                await _service.EliminarCategoriaAsync(claveCategoria);
                return Ok(new { mensaje = $"Categoría {claveCategoria} eliminada correctamente." });
            }
            catch (Exception ex)
            {
                return BadRequest(new { mensaje = "No se pudo eliminar la categoría", detalle = ex.Message });
            }
        }
    }
}