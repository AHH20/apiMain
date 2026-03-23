using AbarrotesRS.DTO;
using AbarrotesRS.Interfaces;
using AbarrotesRS.Services.Interfaces;
using AbarrotesRS.BasedeDatos.Models;

namespace AbarrotesRS.Services.Implementations
{
    public class EquivalenciaUnidadService : IEquivalenciaUnidadService
    {
        private readonly IEquivalenciaUnidadRepository _repository;

        public EquivalenciaUnidadService(IEquivalenciaUnidadRepository repository)
        {
            _repository = repository;
        }

        // Ahora devuelve IEnumerable de CreateDTO según tu instrucción
        public async Task<IEnumerable<EquivalenciaUnidadCreateDTO>> GetAllAsync()
        {
            var entities = await _repository.GetAllAsync();

            return entities.Select(e => new EquivalenciaUnidadCreateDTO
            {
                claveProducto = e.claveProducto,
                claveUnidadCompra = e.claveUnidadCompra,
                factor_conversion = e.factor_conversion,
                unidad_base = e.unidad_base
            });
        }

        public async Task<EquivalenciaUnidadCreateDTO?> GetByIdAsync(string claveProducto, string claveUnidadCompra)
        {
            if (string.IsNullOrEmpty(claveProducto) || string.IsNullOrEmpty(claveUnidadCompra))
                throw new ArgumentException("Las claves de búsqueda son obligatorias.");

            var entity = await _repository.GetByIdAsync(claveProducto, claveUnidadCompra);

            if (entity == null) return null;

            return new EquivalenciaUnidadCreateDTO
            {
                claveProducto = entity.claveProducto,
                claveUnidadCompra = entity.claveUnidadCompra,
                factor_conversion = entity.factor_conversion,
                unidad_base = entity.unidad_base
            };
        }

        public async Task<EquivalenciaUnidadCreateDTO> CreateAsync(EquivalenciaUnidadCreateDTO dto)
        {
            if (dto == null) throw new ArgumentNullException(nameof(dto));

            // Validaciones de negocio antes de tocar la DB
            if (string.IsNullOrWhiteSpace(dto.claveProducto))
                throw new ArgumentException("Falta la clave del producto.");

            if (dto.factor_conversion <= 0)
                throw new ArgumentException("El factor de conversión debe ser mayor a 0.");

            // El Repository ejecuta el Store Procedure con sus validaciones internas
            var entity = await _repository.CreateAsync(dto);

            return new EquivalenciaUnidadCreateDTO
            {
                claveProducto = entity.claveProducto,
                claveUnidadCompra = entity.claveUnidadCompra,
                factor_conversion = entity.factor_conversion,
                unidad_base = entity.unidad_base
            };
        }

        public async Task<EquivalenciaUnidadCreateDTO> UpdateAsync(string claveProducto, string claveUnidadCompra, EquivalenciaUnidadDTO dto)
        {
            if (dto.factor_conversion <= 0)
                throw new ArgumentException("El factor debe ser positivo.");

            var existe = await _repository.GetByIdAsync(claveProducto, claveUnidadCompra);
            if (existe == null)
                throw new KeyNotFoundException("No existe la equivalencia para actualizar.");

            await _repository.UpdateAsync(claveProducto, claveUnidadCompra, dto);

            // Retornamos el CreateDTO con los datos actualizados
            return new EquivalenciaUnidadCreateDTO
            {
                claveProducto = claveProducto,
                claveUnidadCompra = claveUnidadCompra,
                factor_conversion = dto.factor_conversion,
                unidad_base = dto.unidad_base
            };
        }

        public async Task DeleteAsync(string claveProducto, string claveUnidadCompra)
        {
            if (string.IsNullOrEmpty(claveProducto) || string.IsNullOrEmpty(claveUnidadCompra))
                throw new ArgumentException("Claves inválidas para eliminación.");

            var existe = await _repository.GetByIdAsync(claveProducto, claveUnidadCompra);
            if (existe == null)
                throw new KeyNotFoundException("El registro no existe.");

            await _repository.DeleteAsync(claveProducto, claveUnidadCompra);
        }
    }
}