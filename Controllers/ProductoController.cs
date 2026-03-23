using AbarrotesRS.BasedeDatos.Models;
using AbarrotesRS.DTO;
using AbarrotesRS.Models;
using AbarrotesRS.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace AbarrotesRS.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductoController : ControllerBase
    {
        private readonly IProductosService _service;

        public ProductoController(IProductosService service)
        {
            _service = service;
        }

        // GET: api/Producto
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var productos = await _service.GetAllAsync();
            // Siempre devuelve array, nunca objeto envuelto
            return Ok(productos ?? new List<ProductoEntity>());
        }

        // GET: api/Producto/ConsultarProductoPROD-001
        [HttpGet("ConsultarProducto{claveProducto}")]
        public async Task<IActionResult> GetByClave(string claveProducto)
        {
            var producto = await _service.GetByClaveAsync(claveProducto);
            if (producto == null)
                return NotFound($"No existe el producto con clave {claveProducto}");
            return Ok(producto);
        }

        // POST: api/Producto
        [HttpPost]
        public async Task<IActionResult> Create([FromForm] ProductoDTO dto, [FromForm] IFormFile? Imagen)
        {
            try
            {
                if (Imagen == null || Imagen.Length == 0)
                    return BadRequest(new { Mensaje = "Debes subir una imagen." });

                var nuevoProducto = await _service.CreateAsync(dto, Imagen);
                return CreatedAtAction(nameof(GetByClave),
                    new { claveProducto = nuevoProducto.claveProducto }, nuevoProducto);
            }
            catch (ArgumentException ex) { return BadRequest(ex.Message); }
            catch (Exception ex) { return StatusCode(500, $"Error interno: {ex.Message}"); }
        }

        // PUT: api/Producto/actualizarProducto/PROD-001
        [HttpPut("actualizarProducto/{claveProducto}")]
        public async Task<IActionResult> Update(string claveProducto, [FromForm] ProductoDTO dto, [FromForm] IFormFile? archivoImagen)
        {
            try
            {
                var productoActualizado = await _service.UpdateAsync(claveProducto, dto, archivoImagen);
                return Ok(productoActualizado);
            }
            catch (ArgumentException ex) { return BadRequest(ex.Message); }
            catch (Exception ex) { return StatusCode(500, $"Error interno: {ex.Message}"); }
        }

        // DELETE: api/Producto/eliminarProductoPROD-001
        [HttpDelete("eliminarProducto{claveProducto}")]
        public async Task<IActionResult> Delete(string claveProducto)
        {
            try
            {
                await _service.DeleteAsync(claveProducto);
                return NoContent();
            }
            catch (Exception ex) { return BadRequest(ex.Message); }
        }
    }
}