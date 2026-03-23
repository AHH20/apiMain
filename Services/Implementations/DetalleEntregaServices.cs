using AbarrotesRS.BasedeDatos.Models;
using AbarrotesRS.DTO;
// using AbarrotesRS.DTOs;
using AbarrotesRS.Repositories.Interfaces;
using AbarrotesRS.Services.Interfaces;

namespace AbarrotesRS.Services.Implementations
{
    public class DetalleEntregaService : IDetalleEntregaService
    {
        private readonly IDetalleEntregaRepository _repository;

        public DetalleEntregaService(IDetalleEntregaRepository repository)
        {
            _repository = repository;
        }

        // 1. Obtener detalles de una entrega específica
        public async Task<IEnumerable<DetalleEntregaCreateDTO>> GetDetallesByEntregaAsync(string claveEntrega)
        {
            var entidades = await _repository.GetByEntregaAsync(claveEntrega);

            // Mapeo manual a DTO para mostrar en la interfaz
            return entidades.Select(e => new DetalleEntregaCreateDTO
            {
                claveEntrega = e.claveEntrega,
                claveProveedor = e.claveProveedor,
                claveProducto = e.claveProducto,
                cantidad = e.cantidad,
                precioUnitario = e.precioUnitario,
                subtotal = e.subtotal,
                tipo_detalle = e.tipo_detalle,
                extra = e.extra
            });
        }

        // 2. Crear usando el Procedimiento Almacenado (SP)
        // AQUÍ SE VALIDA QUE SEA COMPRA PEDIDO Y NO DIRECTA
        public async Task CrearDetalleAsync(DetalleEntregaCreateDTO dto)
        {
            // El Repositorio llamará al CALL insertar_detalle_entrega(...)
            // Si el SP detecta que la compra es DIRECTA, lanzará una PostgresException.
            await _repository.InsertarDetalleSPAsync(
                dto.claveEntrega,
                dto.claveProveedor,
                dto.claveProducto,
                dto.cantidad,
                (double)dto.precioUnitario,
                dto.observaciones,
                dto.claveCompra,
                dto.claveUnidadCompra,
                dto.tipo_detalle
            );

            // Nota: No necesitamos SaveChangesAsync aquí porque el SP hace su propio COMMIT.
        }

        // 3. Actualizar datos permitidos usando los 5 parámetros de búsqueda
        public async Task ActualizarDetalleAsync(
            string cEntrega, string cProveedor, string cProducto,
            string tDetalle, bool isExtra, DetalleEntregaUpdateDTO dto)
        {
            // Buscamos el registro único por su llave primaria compuesta de 5 campos
            var detalleExistente = await _repository.GetByIdsAsync(cEntrega, cProveedor, cProducto, tDetalle, isExtra);

            if (detalleExistente == null)
                throw new KeyNotFoundException($"No se encontró el detalle: {cProducto} en la entrega {cEntrega}.");

            // Actualizamos solo los campos operativos permitidos
            detalleExistente.cantidad = dto.cantidad;
            detalleExistente.precioUnitario = dto.precioUnitario;
            detalleExistente.subtotal = dto.cantidad * dto.precioUnitario; // Recálculo automático
            detalleExistente.observaciones = dto.observaciones;

            await _repository.UpdateAsync(detalleExistente);
            await _repository.SaveChangesAsync();
        }

        // 4. Eliminar registro específico
        public async Task EliminarDetalleAsync(
            string cEntrega, string cProveedor, string cProducto,
            string tDetalle, bool isExtra)
        {
            var detalleParaEliminar = await _repository.GetByIdsAsync(cEntrega, cProveedor, cProducto, tDetalle, isExtra);

            if (detalleParaEliminar == null)
                throw new KeyNotFoundException("El registro que intenta eliminar no existe en la base de datos.");

            await _repository.DeleteAsync(detalleParaEliminar);
            await _repository.SaveChangesAsync();
        }
    }
}