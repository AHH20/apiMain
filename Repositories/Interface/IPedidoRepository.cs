using AbarrotesRS.DTO;
using AbarrotesRS.Models;

namespace AbarrotesRS.Repositories.Interface
{
    public interface IPedidoRepository
    {
        // Obtener listado de pedidos (incluyendo detalles y totales)
        Task<IEnumerable<PedidoEntity>> GetAllAsync();

        // Buscar pedido por su clave (ej. PED-1)
        Task<PedidoEntity?> GetByIdAsync(string clavePedido);

        // Crear un nuevo pedido con sus detalles
        Task<PedidoEntity> CreateAsync(PedidoDTO pedido);

        // Actualizar datos del pedido (estado, observaciones, total, etc.)
        Task UpdateAsync(string clavePedido, PedidoDTO pedido);

        // Eliminación lógica (cambiar estado a cancelado/inactivo)
        Task DeleteAsync(string clavePedido);
    }
}
