using AbarrotesRS.BasedeDatos.Models;
using AbarrotesRS.DTO;
using AbarrotesRS.Repositories.Interface;
using AbarrotesRS.Services.Interface;

namespace AbarrotesRS.Services
{
    public class UnidadMedidaService : IUnidadMedidaService
    {
        private readonly IUnidadMedidaRepository _repository;

        // Inyección del repositorio por constructor
        public UnidadMedidaService(IUnidadMedidaRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<UnidadMedidaEntity>> ListarUnidadesAsync()
        {
            return await _repository.GetAllAsync();
        }

        public async Task<UnidadMedidaEntity?> ObtenerPorIdAsync(string claveUnidad)
        {
            if (string.IsNullOrWhiteSpace(claveUnidad)) return null;
            return await _repository.GetByIdAsync(claveUnidad);
        }

        public async Task<UnidadMedidaEntity> RegistrarUnidadAsync(UnidadMedidaDTO dto)
        {
            // 🔹 Validaciones básicas (Estilo Cliente)
            if (dto == null)
                throw new ArgumentException("Los datos de la unidad son obligatorios.");

            if (string.IsNullOrWhiteSpace(dto.nombreUnidad))
                throw new ArgumentException("El nombre de la unidad es obligatorio.");

            if (string.IsNullOrWhiteSpace(dto.abreviatura))
                throw new ArgumentException("La abreviatura es obligatoria.");

            // 🔹 Mapeo DTO → Entidad
            var unidad = new UnidadMedidaEntity
            {
                nombreUnidad = dto.nombreUnidad.Trim().ToUpper(),
                abreviatura = dto.abreviatura.Trim(),
                tipoStock = dto.tipoStock,
                estado = dto.estado
            };

            try
            {
                // El Repo ejecuta el SP y retorna la entidad con su clave generada
                return await _repository.CreateAsync(unidad);
            }
            catch (Exception ex)
            {
                // Captura el RAISE EXCEPTION de la base de datos
                throw new Exception(ex.Message);
            }
        }

        public async Task ActualizarUnidadAsync(string claveUnidad, UnidadMedidaDTO dto)
        {
            // 1. Validación de nulidad del objeto y la clave principal
            if (dto == null || string.IsNullOrWhiteSpace(claveUnidad))
                throw new ArgumentException("La clave y el cuerpo de los datos son obligatorios para actualizar.");

            // 2. Validaciones de campos específicos del DTO (Evitar nulos o vacíos)
            if (string.IsNullOrWhiteSpace(dto.nombreUnidad))
                throw new ArgumentException("El nombre de la unidad no puede ser nulo o estar vacío.");

            if (string.IsNullOrWhiteSpace(dto.abreviatura))
                throw new ArgumentException("La abreviatura es obligatoria para la actualización.");

            // Opcional: Validar que el tipo de stock no sea un valor inválido si es string
            if (string.IsNullOrWhiteSpace(dto.tipoStock))
                throw new ArgumentException("El tipo de stock debe ser especificado.");

            // 🔹 Mapeo DTO → Entidad (Solo si pasó las validaciones)
            var unidad = new UnidadMedidaEntity
            {
                claveUnidad = claveUnidad.Trim(),
                nombreUnidad = dto.nombreUnidad.Trim().ToUpper(),
                abreviatura = dto.abreviatura.Trim(),
                tipoStock = dto.tipoStock.Trim(),
                estado = dto.estado
            };

            try
            {
                // Ejecuta la actualización en el repositorio (llama al SP)
                await _repository.UpdateAsync(unidad);
            }
            catch (Exception ex)
            {
                // Captura el error de base de datos (ej. si la clave no existe)
                throw new Exception(ex.Message);
            }
        }
        public async Task EliminarUnidadAsync(string claveUnidad)
        {
            if (string.IsNullOrWhiteSpace(claveUnidad))
                throw new ArgumentException("La clave de unidad es obligatoria.");

            try
            {
                // El repositorio llama al Task del repo (SP eliminar_unidad_medida)
                await _repository.DeleteAsync(claveUnidad);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
    }
}