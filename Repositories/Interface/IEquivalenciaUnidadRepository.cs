using AbarrotesRS.BasedeDatos.Models;
using AbarrotesRS.DTO;

namespace AbarrotesRS.Interfaces
{
    public interface IEquivalenciaUnidadRepository
    {
        // Obtener todas las equivalencias (usando el DTO de creación para ver los datos planos)
        Task<IEnumerable<EquivalenciaUnidadCreateDTO>> GetAllAsync();

        // Obtener una específica por su clave compuesta
        Task<EquivalenciaUnidadEntity?> GetByIdAsync(string claveProducto, string claveUnidadCompra);

        // Crear usando el Store Procedure
        Task<EquivalenciaUnidadEntity> CreateAsync(EquivalenciaUnidadCreateDTO dto);

        // Actualizar datos de conversión
        Task UpdateAsync(string claveProducto, string claveUnidadCompra, EquivalenciaUnidadDTO dto);

        // Eliminar la relación
        Task DeleteAsync(string claveProducto, string claveUnidadCompra);
    }
}