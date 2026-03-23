using AbarrotesRS.BasedeDatos.Models;
using AbarrotesRS.DTO;

namespace AbarrotesRS.Services.Interface
{
    public interface IProveedorService
    {
        // Obtener la lista de todos los proveedores (entidad base)
        Task<IEnumerable<ProveedorEntity>> ListarProveedoresAsync();

        // Obtener un proveedor específico
        Task<ProveedorEntity?> ObtenerPorIdAsync(string claveProveedor);

        Task<List<ProveedorResponseDTO>> ObtenerProveedoresAsync();

        // Registrar: Aquí recibimos el DTO plano que contiene todos los campos posibles
        // El Service se encargará de validar si vienen los campos de Empresa o Independiente
        Task<ProveedorEntity> RegistrarProveedorAsync(ProveedorCreateDTO dto);

        // Actualizar: Recibe la clave de la URL y el cuerpo con los cambios
        Task ActualizarProveedorAsync(string claveProveedor, ProveedorCreateDTO dto);

        // Eliminar: Ejecuta la lógica híbrida del SP (Baja lógica o física)
        Task EliminarProveedorAsync(string claveProveedor);
    }
}