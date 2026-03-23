using AbarrotesRS.DTO;

namespace AbarrotesRS.Services.Interface
{
    public interface IDetallePedidoService
    {
        // Obtener todos los detalles (mapeados a DTO para la vista)
        Task<IEnumerable<DetallePedidoCreateDTO>> GetAllDetailsAsync();

        // Buscar un detalle específico por su llave compuesta
        Task<DetallePedidoCreateDTO?> GetDetailByIdAsync(string clavePedido, string claveProducto);

        // Crear el detalle (aquí es donde se captura la excepción si el SP falla)
        Task<DetallePedidoCreateDTO> CreateDetailAsync(DetallePedidoCreateDTO detalleDto);

        // Actualizar el detalle (usando el DTO de actualización que definimos)
        Task<bool> UpdateDetailAsync(string clavePedido, string claveProducto, DetallePedidoDTO detalleDto);

        // Eliminar el detalle y retornar si la operación fue exitosa
        Task<bool> DeleteDetailAsync(string clavePedido, string claveProducto);
    }
}