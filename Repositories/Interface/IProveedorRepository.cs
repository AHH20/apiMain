using AbarrotesRS.BasedeDatos.Models;
using AbarrotesRS.DTO;

namespace AbarrotesRS.Repositories.Interface
{
    public interface IProveedorRepository
    {
        // Consultar todos los proveedores
        Task<IEnumerable<ProveedorEntity>> GetAllAsync();

        // Consultar un proveedor por su identificador único (Clave/RFC)
        Task<ProveedorEntity?> GetByIdAsync(string idProveedor);

        Task<List<ProveedorResponseDTO>> GetProveedoresAsync();

        // Insertar un nuevo proveedor (Capturando la PK generada por SP)
        Task<ProveedorEntity> CreateAsync(ProveedorCreateDTO proveedorDto);
        // Actualizar datos del proveedor
        Task UpdateAsync(string claveUrl, ProveedorCreateDTO proveedorDto);

        // Eliminar por identificador
        Task DeleteAsync(string idProveedor);
    }
}