using AbarrotesRS.BasedeDatos.Models;
using AbarrotesRS.Models;

namespace AbarrotesRS.Repositories.Interface
{
    public interface ICategoriaRepository
    {
        // Obtener todas las categorías (Listado completo)
        Task<IEnumerable<CategoriaEntity>> GetAllAsync();

        // Obtener una categoría específica por su clave primaria
        Task<CategoriaEntity?> GetByIdAsync(string clave);

        // Crear una nueva categoría recibiendo la entidad ya mapeada
        Task<CategoriaEntity> CreateAsync(CategoriaEntity categoria);

        // Actualizar una categoría existente usando el objeto entidad
        Task UpdateAsync(string clave, CategoriaEntity categoria);

        // Eliminar una categoría de la base de datos
        Task DeleteAsync(string clave);
    }
}