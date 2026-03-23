using AbarrotesRS.DTO;
using AbarrotesRS.Models;
using AbarrotesRS.Repositories.Interface;
using AbarrotesRS.Services.Interface;

namespace AbarrotesRS.Services.Implementations
{
    public class PedidoService : IPedidoService
    {
        private readonly IPedidoRepository _pedidoRepository;

        public PedidoService(IPedidoRepository pedidoRepository)
        {
            _pedidoRepository = pedidoRepository;
        }

        public async Task<IEnumerable<PedidoEntity>> GetAllAsync()
        {
            return await _pedidoRepository.GetAllAsync();
        }

        public async Task<PedidoEntity?> GetByIdAsync(string clave_pedido)
        {
            if (string.IsNullOrWhiteSpace(clave_pedido))
                throw new ArgumentException("La clave del pedido no puede ser nula o vacía.");

            return await _pedidoRepository.GetByIdAsync(clave_pedido);
        }

        public async Task<PedidoEntity> CreateAsync(PedidoDTO pedido)
        {
            // Validaciones sencillas
            if (pedido == null)
                throw new ArgumentNullException(nameof(pedido), "El pedido no puede ser nulo.");


            if (string.IsNullOrWhiteSpace(pedido.estado))
                throw new ArgumentException("El estado del pedido es obligatorio.");

            if (string.IsNullOrWhiteSpace(pedido.ClaveEmpleado))
                throw new ArgumentException("La clave del empleado es obligatoria.");

            if (string.IsNullOrWhiteSpace(pedido.ClaveProveedor))
                throw new ArgumentException("La clave del proveedor es obligatoria.");

            if (pedido.total <= 0)
                throw new ArgumentException("El total del pedido debe ser mayor a 0.");

            // Delegar al repositorio y retornar la entidad creada
            return await _pedidoRepository.CreateAsync(pedido);
        }

        public async Task UpdateAsync(string clave_pedido, PedidoDTO pedido)
        {
            if (string.IsNullOrWhiteSpace(clave_pedido))
                throw new ArgumentException("La clave del pedido no puede ser nula o vacía.");

            if (pedido == null)
                throw new ArgumentNullException(nameof(pedido));

            await _pedidoRepository.UpdateAsync(clave_pedido, pedido);

            // Mensaje de confirmación
            Console.WriteLine($"Pedido {clave_pedido} actualizado correctamente.");
        }

        public async Task DeleteAsync(string clave_pedido)
        {
            if (string.IsNullOrWhiteSpace(clave_pedido))
                throw new ArgumentException("La clave del pedido no puede ser nula o vacía.");

            await _pedidoRepository.DeleteAsync(clave_pedido);

            // Mensaje de confirmación
            Console.WriteLine($"Pedido {clave_pedido} eliminado (cancelado) correctamente.");
        }

    }
}
