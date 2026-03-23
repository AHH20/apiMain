using AbarrotesRS.BasedeDatos.Models;

namespace AbarrotesRS.Repositories.Interfaces
{
    public interface IDetalleEntregaRepository
    {
        // --- CONSULTAS (Lectura) ---

        // Obtener todos los detalles de una entrega específica
        Task<IEnumerable<DetalleEntregaEntity>> GetByEntregaAsync(string claveEntrega);

        // Buscar un registro específico por su llave primaria compuesta (5 campos)
        Task<DetalleEntregaEntity?> GetByIdsAsync(
            string claveEntrega,
            string claveProveedor,
            string claveProducto,
            string tipo_detalle,
            bool extra);

        // --- OPERACIONES (Escritura) ---

        // Método principal: Llama al SP 'insertar_detalle_entrega' 
        // Este es el que ejecutará las validaciones de Compra Pedido vs Directa
        Task InsertarDetalleSPAsync(
            string claveEntrega,
            string claveProveedor,
            string claveProducto,
            decimal cantidad,
            double precioUnitario,
            string? observaciones,
            string claveCompra,
            string claveUnidadCompra,
            string tipoDetalle);

        // Actualizar datos editables (Precio, Cantidad, Observaciones)
        Task UpdateAsync(DetalleEntregaEntity detalle);

        // Eliminar un detalle específico
        Task DeleteAsync(DetalleEntregaEntity detalle);

        // Confirmar cambios en la DB
        Task SaveChangesAsync();
    }
}