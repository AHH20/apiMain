using Microsoft.AspNetCore.Mvc;
using AbarrotesRS.DTO;
using AbarrotesRS.Services.Interface;

namespace AbarrotesRS.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProveedorController : ControllerBase
    {
        private readonly IProveedorService _service;

        // Inyección del servicio mediante el constructor
        public ProveedorController(IProveedorService service)
        {
            _service = service;
        }

        // GET: api/Proveedor
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var proveedores = await _service.ListarProveedoresAsync();
                if (proveedores == null || !proveedores.Any())
                    return Ok(new { Mensaje = "No hay proveedores registrados actualmente." });

                return Ok(proveedores);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Mensaje = "Error al obtener proveedores.", Detalle = ex.Message });
            }
        }

        // GET: api/Proveedor/{clave}
        [HttpGet("{claveProveedor}")]
        public async Task<IActionResult> GetById(string claveProveedor)
        {
            try
            {
                var proveedor = await _service.ObtenerPorIdAsync(claveProveedor);
                if (proveedor == null)
                    return NotFound(new { Mensaje = $"El proveedor con clave {claveProveedor} no existe." });

                return Ok(proveedor);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Mensaje = "Error al consultar el proveedor.", Detalle = ex.Message });
            }
        }

        // GET: api/Proveedor/{detalle}
        [HttpGet("detalle")]
        public async Task<IActionResult> GetDetalle()
        {
            var data = await _service.ObtenerProveedoresAsync();
            return Ok(data);
        }

        // POST: api/Proveedor
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] ProveedorCreateDTO dto)
        {
            try
            {
                var nuevoProveedor = await _service.RegistrarProveedorAsync(dto);
                return Ok(new
                {
                    Mensaje = "Proveedor registrado exitosamente.",
                    Datos = nuevoProveedor
                });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { Mensaje = "Error de validación.", Detalle = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Mensaje = "Error interno en el servidor.", Detalle = ex.Message });
            }
        }

        // PUT: api/Proveedor/actualizar/{clave}
        [HttpPut("actualizarProveedor/{claveProveedor}")]
        public async Task<IActionResult> Update(string claveProveedor, [FromBody] ProveedorCreateDTO dto)
        {
            try
            {
                await _service.ActualizarProveedorAsync(claveProveedor, dto);
                return Ok(new { Mensaje = $"El proveedor {claveProveedor} ha sido actualizado correctamente." });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { Mensaje = "Datos de actualización inválidos.", Detalle = ex.Message });
            }
            catch (Exception ex)
            {
                // Aquí capturamos el RAISE EXCEPTION si el proveedor no existe o la migración falla
                return StatusCode(500, new { Mensaje = "Error al actualizar el proveedor.", Detalle = ex.Message });
            }
        }

        // DELETE: api/Proveedor/eliminar/{clave}
        [HttpDelete("eliminarProveedor/{claveProveedor}")]
        public async Task<IActionResult> Delete(string claveProveedor)
        {
            try
            {
                await _service.EliminarProveedorAsync(claveProveedor);
                return Ok(new { Mensaje = "Proceso de eliminación/desactivación completado." });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { Mensaje = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Mensaje = "Error al procesar la baja.", Detalle = ex.Message });
            }
        }
    }
}