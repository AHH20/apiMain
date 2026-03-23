
using AbarrotesRS.BasedeDatos.Models;
using AbarrotesRS.DTO;
using AbarrotesRS.Models;
using AbarrotesRS.Repositories.Interface;
using AbarrotesRS.Services.Interface;

namespace AbarrotesRS.Services.Implementations
{
    public class CategoriaService : ICategoriaService
    {
        private readonly ICategoriaRepository _repository;

        public CategoriaService(ICategoriaRepository repository)
        {
            _repository = repository;
        }

        // Cambiado a CategoriaEntity para que incluya la PK en el JSON
        public async Task<IEnumerable<CategoriaEntity>> ListarCategoriasAsync()
        {
            var entidades = await _repository.GetAllAsync();

            if (entidades == null || !entidades.Any())
                throw new InvalidOperationException("No hay categorías registradas.");

            return entidades;
        }

        // Cambiado a CategoriaEntity para que el Controller reciba la clave
        public async Task<CategoriaEntity?> ObtenerPorIdAsync(string clave)
        {
            if (string.IsNullOrWhiteSpace(clave))
                throw new ArgumentException("La clave es obligatoria");

            var entidad = await _repository.GetByIdAsync(clave);

            if (entidad == null)
                throw new InvalidOperationException("Categoría no encontrada");

            return entidad;
        }

        // Recibe DTO (entrada limpia) pero retorna Entity (salida completa con PK)
        public async Task<CategoriaEntity> RegistrarCategoriaAsync(CategoriaDTO dto)
        {
            if (string.IsNullOrWhiteSpace(dto.nombre))
                throw new ArgumentException("El NOMBRE de la categoría es obligatorio.");

            if (string.IsNullOrWhiteSpace(dto.descripcion))
                throw new ArgumentException("La DESCRIPCIÓN de la categoría es obligatoria.");

            var nuevaEntidad = new CategoriaEntity
            {
                nombre = dto.nombre.Trim(),
                descripcion = dto.descripcion.Trim()
            };

            // El repo llena la clave y nos devuelve la entidad completa
            return await _repository.CreateAsync(nuevaEntidad);
        }

        public async Task ActualizarCategoriaAsync(string clave, CategoriaDTO dto)
        {
            if (string.IsNullOrWhiteSpace(clave))
                throw new ArgumentException("La clave es requerida.");

            var existe = await _repository.GetByIdAsync(clave);
            if (existe == null)
                throw new InvalidOperationException("La categoría no existe.");

            var entidadActualizada = new CategoriaEntity
            {
                claveCategoria = clave.Trim(),
                nombre = dto.nombre.Trim(),
                descripcion = dto.descripcion.Trim()
            };

            await _repository.UpdateAsync(clave, entidadActualizada);
        }

        public async Task EliminarCategoriaAsync(string clave)
        {
            if (string.IsNullOrWhiteSpace(clave))
                throw new ArgumentException("Se requiere una clave válida.");

            await _repository.DeleteAsync(clave);
        }
    }
}