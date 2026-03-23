using AbarrotesRS.BasedeDatos.Models;
using AbarrotesRS.DTO;

namespace AbarrotesRS.Services.Interface
{
    public interface ICompraService
    {
        // Obtener la lista de todas las compras (entidad base con sus especializaciones)
        Task<IEnumerable<CompraEntity>> ListarComprasAsync();

        // Obtener una compra específica por su clave única
        Task<CompraEntity?> ObtenerPorIdAsync(string claveCompra);

        // Registrar: Recibe el DTO plano que el SP procesará para Pedido o Directa
        // Retorna un bool indicando si la operación fue exitosa
        Task<bool> RegistrarCompraAsync(CompraCreateDTO dto);

        // Actualizar: Si se requiere modificar datos generales de la compra
        Task ActualizarCompraAsync(string claveCompra, CompraCreateDTO dto);

        // Eliminar: Realiza el borrado de la compra y sus especializaciones
        Task EliminarCompraAsync(string claveCompra);
    }
}