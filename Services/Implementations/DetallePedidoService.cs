using AbarrotesRS.DTO;
using AbarrotesRS.Models;
using AbarrotesRS.Repositories.Interface;
using AbarrotesRS.Services.Interface;

namespace AbarrotesRS.Services.Implementations
{
    public class DetallePedidoService : IDetallePedidoService
    {
        private readonly IDetallePedidoRepository _repository;

        public DetallePedidoService(IDetallePedidoRepository repository)
        {
            _repository = repository;
        }

        // 1. Cumpliendo: Task<IEnumerable<DetallePedidoCreateDTO>> GetAllDetailsAsync()
        public async Task<IEnumerable<DetallePedidoCreateDTO>> GetAllDetailsAsync()
        {
            return await _repository.GetAllAsync();
        }

        // 2. Cumpliendo: Task<DetallePedidoCreateDTO?> GetDetailByIdAsync(string clavePedido, string claveProducto)
        public async Task<DetallePedidoCreateDTO?> GetDetailByIdAsync(string clavePedido, string claveProducto)
        {
            if (string.IsNullOrWhiteSpace(clavePedido) || string.IsNullOrWhiteSpace(claveProducto))
                throw new ArgumentException("Las llaves son obligatorias.");

            var entity = await _repository.GetByIdAsync(clavePedido, claveProducto);

            if (entity == null) return null;

            return new DetallePedidoCreateDTO
            {
                ClavePedido = entity.Clavepedido,
                Claveproducto = entity.Claveproducto,
                cantidad = entity.cantidad,
                descripcion = entity.descripcion,
                tipo_detalle = entity.tipo_detalle
            };
        }

        // 3. Cumpliendo: Task<DetallePedidoCreateDTO> CreateDetailAsync(DetallePedidoCreateDTO detalleDto)
        public async Task<DetallePedidoCreateDTO> CreateDetailAsync(DetallePedidoCreateDTO detalleDto)
        {
            if (detalleDto == null) throw new ArgumentNullException(nameof(detalleDto));

            // Validaciones básicas de campos vacíos
            if (string.IsNullOrWhiteSpace(detalleDto.ClavePedido) || string.IsNullOrWhiteSpace(detalleDto.Claveproducto))
                throw new ArgumentException("Clave de pedido y producto son requeridas.");

            if (detalleDto.cantidad <= 0)
                throw new ArgumentException("La cantidad debe ser mayor a cero.");

            // El repo devuelve Entity, el Service lo mapea de vuelta a DTO para cumplir el contrato
            var entity = await _repository.CreateAsync(detalleDto);

            return new DetallePedidoCreateDTO
            {
                ClavePedido = entity.Clavepedido,
                Claveproducto = entity.Claveproducto,
                cantidad = entity.cantidad,
                descripcion = entity.descripcion,
                tipo_detalle = entity.tipo_detalle
            };
        }

        // 4. Cumpliendo: Task<bool> UpdateDetailAsync(string clavePedido, string claveProducto, DetallePedidoDTO detalleDto)
        public async Task<bool> UpdateDetailAsync(string clavePedido, string claveProducto, DetallePedidoDTO detalleDto)
        {
            if (string.IsNullOrWhiteSpace(clavePedido) || string.IsNullOrWhiteSpace(claveProducto))
                return false;

            var existe = await _repository.GetByIdAsync(clavePedido, claveProducto);
            if (existe == null) return false;

            if (detalleDto.cantidad <= 0)
                throw new ArgumentException("Cantidad inválida.");

            await _repository.UpdateAsync(clavePedido, claveProducto, detalleDto);
            return true;
        }

        // 5. Cumpliendo: Task<bool> DeleteDetailAsync(string clavePedido, string claveProducto)
        public async Task<bool> DeleteDetailAsync(string clavePedido, string claveProducto)
        {
            if (string.IsNullOrWhiteSpace(clavePedido) || string.IsNullOrWhiteSpace(claveProducto))
                return false;

            var existe = await _repository.GetByIdAsync(clavePedido, claveProducto);
            if (existe == null) return false;

            await _repository.DeleteAsync(clavePedido, claveProducto);
            return true;
        }
    }
}