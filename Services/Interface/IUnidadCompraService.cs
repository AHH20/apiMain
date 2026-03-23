using AbarrotesRS.BasedeDatos.Models;
using AbarrotesRS.DTO;

namespace AbarrotesRS.Services.Interface
{
    public interface IUnidadCompraService
    {
        /* Obtener el listado completo de unidades */
        Task<IEnumerable<UnidadCompraEntity>> ObtenerTodasAsync();

        /* Buscar una unidad específica por su clave única */
        Task<UnidadCompraEntity?> ObtenerPorClaveAsync(string claveUnidadCompra);

        /* Crear una nueva unidad (Aquí es donde pasamos los datos para el SP) */
        Task<UnidadCompraEntity> CrearUnidadAsync(UnidadCompraDTO unidadCompra);

        /* Actualizar una unidad existente */
        Task ActualizarUnidadAsync(string claveUnidadCompra, UnidadCompraDTO unidadCompra);
        /* Eliminar unidad del catálogo */
        Task EliminarUnidadAsync(string claveUnidadCompra);
    }
}