using AbarrotesRS.BasedeDatos.Models;
using AbarrotesRS.DTO;
using AbarrotesRS.Repositories.Interface;
using AbarrotesRS.Services.Interface;

namespace AbarrotesRS.Services.Implementations
{
    public class UnidadCompraService : IUnidadCompraService
    {
        private readonly IUnidadCompraRepository _repository;

        public UnidadCompraService(IUnidadCompraRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<UnidadCompraEntity>> ObtenerTodasAsync()
        {
            return await _repository.GetAllAsync();
        }

        public async Task<UnidadCompraEntity?> ObtenerPorClaveAsync(string claveUnidadCompra)
        {
            if (string.IsNullOrWhiteSpace(claveUnidadCompra))
                throw new ArgumentException("La clave de búsqueda no puede estar vacía.");

            return await _repository.GetByIdAsync(claveUnidadCompra);
        }

        public async Task<UnidadCompraEntity> CrearUnidadAsync(UnidadCompraDTO unidadCompraDto)
        {
            // Validaciones básicas de nulidad
            if (unidadCompraDto == null)
                throw new ArgumentNullException(nameof(unidadCompraDto), "Los datos de la unidad son nulos.");

            ValidarDto(unidadCompraDto);

            // Mapeo de DTO a Entidad (La clave se genera en el DB via SP)
            var nuevaEntidad = new UnidadCompraEntity
            {
                nombre_unidad = unidadCompraDto.nombre_unidad,
                abreviatura = unidadCompraDto.abreviatura,
                tipo_stock = unidadCompraDto.tipo_stock,
                estado = unidadCompraDto.estado
            };

            return await _repository.CreateAsync(nuevaEntidad);
        }

        public async Task ActualizarUnidadAsync(string claveUnidadCompra, UnidadCompraDTO unidadCompraDto)
        {
            if (string.IsNullOrWhiteSpace(claveUnidadCompra))
                throw new ArgumentException("La clave de la unidad es obligatoria para la actualización.");

            if (unidadCompraDto == null)
                throw new ArgumentNullException(nameof(unidadCompraDto));

            ValidarDto(unidadCompraDto);

            // Mapeo para enviar al repositorio
            var entidadActualizada = new UnidadCompraEntity
            {    claveUnidadCompra=claveUnidadCompra,
                nombre_unidad = unidadCompraDto.nombre_unidad,
                abreviatura = unidadCompraDto.abreviatura,
                tipo_stock = unidadCompraDto.tipo_stock,
                estado = unidadCompraDto.estado
            };

            await _repository.UpdateAsync( entidadActualizada);
        }

        public async Task EliminarUnidadAsync(string claveUnidadCompra)
        {
            if (string.IsNullOrWhiteSpace(claveUnidadCompra))
                throw new ArgumentException("Debe proporcionar una clave válida para eliminar.");

            await _repository.DeleteAsync(claveUnidadCompra);
        }

        /* Método privado de validación para evitar duplicar lógica */
        private void ValidarDto(UnidadCompraDTO dto)
        {
            if (string.IsNullOrWhiteSpace(dto.nombre_unidad))
                throw new ArgumentException("El nombre de la unidad es obligatorio.");

            if (string.IsNullOrWhiteSpace(dto.abreviatura))
                throw new ArgumentException("La abreviatura es obligatoria.");

            if (string.IsNullOrWhiteSpace(dto.tipo_stock))
                throw new ArgumentException("El tipo de stock (entero/decimal) es obligatorio.");
        }
    }
}