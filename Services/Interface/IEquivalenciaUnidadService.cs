using AbarrotesRS.DTO;

namespace AbarrotesRS.Services.Interfaces
{
    public interface IEquivalenciaUnidadService
    {
        // ERROR CORREGIDO: Debe ser CreateDTO para que Angular vea las llaves en la tabla
        Task<IEnumerable<EquivalenciaUnidadCreateDTO>> GetAllAsync();

        // ERROR CORREGIDO: Debe retornar el CreateDTO para identificar el registro
        Task<EquivalenciaUnidadCreateDTO?> GetByIdAsync(string claveProducto, string claveUnidadCompra);

        // ERROR CORREGIDO: Retorna CreateDTO (el objeto completo post-inserción)
        Task<EquivalenciaUnidadCreateDTO> CreateAsync(EquivalenciaUnidadCreateDTO dto);

        // Recibe DTO (solo datos editables) pero devuelve CreateDTO (objeto completo actualizado)
        Task<EquivalenciaUnidadCreateDTO> UpdateAsync(string claveProducto, string claveUnidadCompra, EquivalenciaUnidadDTO dto);

        Task DeleteAsync(string claveProducto, string claveUnidadCompra);
    }
}