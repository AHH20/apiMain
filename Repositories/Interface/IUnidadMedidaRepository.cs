using AbarrotesRS.BasedeDatos.Models;

namespace AbarrotesRS.Repositories.Interface
{
    public interface IUnidadMedidaRepository
    {
        // Consultar todas las unidades
        Task<IEnumerable<UnidadMedidaEntity>> GetAllAsync();

        // Consultar una por su clave (Recordando que usas varchar(18) con funciones)
        Task<UnidadMedidaEntity?> GetByIdAsync(string claveUnidad);

        // Insertar
        Task<UnidadMedidaEntity> CreateAsync(UnidadMedidaEntity unidadMedida);

        // Actualizar
        Task UpdateAsync(UnidadMedidaEntity unidadMedida);

        // Eliminar
        Task DeleteAsync(string claveUnidad);
    }
}
