using AbarrotesRS.BasedeDatos.Models;
using AbarrotesRS.Models;

namespace AbarrotesRS.Repositories.Interface
{
    public interface IUnidadCompraRepository
    {
        /* Consultar todas las unidades de compra */
        Task<IEnumerable<UnidadCompraEntity>> GetAllAsync();

        /* Consultar por su clave única (varchar 18) */
        Task<UnidadCompraEntity?> GetByIdAsync(string claveUnidadCompra);

        /* Insertar nueva unidad de compra */
        Task<UnidadCompraEntity> CreateAsync(UnidadCompraEntity unidadCompra);

        /* Actualizar unidad existente */
        Task UpdateAsync(UnidadCompraEntity unidadCompra);

        /* Eliminar por clave */
        Task DeleteAsync(string claveUnidadCompra);
    }
}