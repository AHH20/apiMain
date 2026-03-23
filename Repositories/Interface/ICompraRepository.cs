using AbarrotesRS.BasedeDatos.Models;
using AbarrotesRS.DTO;

namespace AbarrotesRS.Repositories.Interface
{
    public interface ICompraRepository
    {
        // Consultar todas las compras (incluyendo sus detalles de Pedido o Directa)
        Task<IEnumerable<CompraEntity>> GetAllAsync();

        // Consultar una compra específica por su ClaveCompra
        Task<CompraEntity?> GetByIdAsync(string claveCompra);

        // Insertar una nueva compra (Llamando al SP que creamos)
        // Usamos el DTO "aplanado" que contiene campos de padre e hijas
        Task<bool> CreateAsync(CompraCreateDTO compraDto);

        // Actualizar datos de la compra (si aplica, aunque usualmente las compras son históricas)
        Task UpdateAsync(string claveCompra, CompraCreateDTO compraDto);

        // Eliminar una compra (borrado en cascada por la relación TPT)
        Task DeleteAsync(string claveCompra);
    }
}