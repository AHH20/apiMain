using AbarrotesRS.DTO;
using AbarrotesRS.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Npgsql; // Para capturar excepciones específicas de Postgres

namespace AbarrotesRS.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EquivalenciaUnidadController : ControllerBase
    {
        private readonly IEquivalenciaUnidadService _service;

        public EquivalenciaUnidadController(IEquivalenciaUnidadService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var lista = await _service.GetAllAsync();
            if (lista == null || !lista.Any())
            {
                return NotFound(new { mensaje = "No se encontraron registros de equivalencias." });
            }
            return Ok(lista);
        }

        [HttpGet("consultarEquivalenciaUnidad/{claveProducto}/{claveUnidad}")]
        public async Task<IActionResult> GetById(string claveProducto, string claveUnidad)
        {
            var resultado = await _service.GetByIdAsync(claveProducto, claveUnidad);
            if (resultado == null)
            {
                return NotFound(new { mensaje = $"No existe una equivalencia para el producto {claveProducto} con la unidad {claveUnidad}." });
            }
            return Ok(resultado);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] EquivalenciaUnidadCreateDTO dto)
        {
            if (dto == null) return BadRequest(new { mensaje = "Los datos de la equivalencia son requeridos." });

            try
            {
                var nuevo = await _service.CreateAsync(dto);
                return CreatedAtAction(nameof(GetById),
                    new { claveProducto = nuevo.claveProducto, claveUnidad = nuevo.claveUnidadCompra },
                    nuevo);
            }
            catch (Exception ex)
            {
                // Aquí atrapamos los RAISE EXCEPTION de tu Store Procedure
                return BadRequest(new { mensaje = "Error al crear: " + ex.Message });
            }
        }

        [HttpPut("actualizarEquivalenciaUnidad/{claveProducto}/{claveUnidad}")]
        public async Task<IActionResult> Update(string claveProducto, string claveUnidad, [FromBody] EquivalenciaUnidadDTO dto)
        {
            if (dto == null) return BadRequest(new { mensaje = "Datos para actualización incompletos." });

            try
            {
                var actualizado = await _service.UpdateAsync(claveProducto, claveUnidad, dto);
                return Ok(new { mensaje = "Registro actualizado correctamente", data = actualizado });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { mensaje = ex.Message });
            }
            catch (Exception ex)
            {
                return BadRequest(new { mensaje = "Error al actualizar: " + ex.Message });
            }
        }

        [HttpDelete("{claveProducto}/{claveUnidad}")]
        public async Task<IActionResult> Delete(string claveProducto, string claveUnidad)
        {
            try
            {
                await _service.DeleteAsync(claveProducto, claveUnidad);
                return Ok(new { mensaje = "Equivalencia eliminada con éxito." });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { mensaje = ex.Message });
            }
            catch (Exception ex)
            {
                return BadRequest(new { mensaje = "Error al eliminar: " + ex.Message });
            }
        }
    }
}