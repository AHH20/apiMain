using AbarrotesRS.BasedeDatos.Models;
using AbarrotesRS.DTO;
using AbarrotesRS.Repositories.Interface;
using AbarrotesRS.Services.Interface;

namespace AbarrotesRS.Services
{
    public class UnidadVentaService : IUnidadVentaService
    {
        private readonly IUnidadVentaRepository _repository;

        // Inyección del repositorio de Unidad de Venta
        public UnidadVentaService(IUnidadVentaRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<UnidadVentaEntity>> ListarUnidadesVentaAsync()
        {
            return await _repository.GetAllAsync();
        }

        public async Task<UnidadVentaEntity?> ObtenerPorIdAsync(string claveUnidadVenta)
        {
            if (string.IsNullOrWhiteSpace(claveUnidadVenta)) return null;
            return await _repository.GetByIdAsync(claveUnidadVenta);
        }

        public async Task<UnidadVentaEntity> RegistrarUnidadVentaAsync(UnidadVentaDTO dto)
        {
            // 🔹 Validaciones de integridad del DTO
            if (dto == null)
                throw new ArgumentException("Los datos de la unidad de venta son obligatorios.");

            if (string.IsNullOrWhiteSpace(dto.nombreUnidad))
                throw new ArgumentException("El nombre de la unidad de venta es obligatorio.");

            if (string.IsNullOrWhiteSpace(dto.abreviatura))
                throw new ArgumentException("La abreviatura es obligatoria.");

            if (string.IsNullOrWhiteSpace(dto.tipoValor))
                throw new ArgumentException("El tipo de valor (entero/decimal) es obligatorio.");

            // 🔹 Mapeo DTO → Entidad
            var unidad = new UnidadVentaEntity
            {
                nombreUnidad = dto.nombreUnidad.Trim().ToUpper(),
                abreviatura = dto.abreviatura.Trim(), // Las abreviaturas suelen ser Case-Sensitive (Caj, kg)
                tipoValor = dto.tipoValor.Trim().ToLower(),
                estado = dto.estado
            };

            try
            {
                // El repositorio ejecuta el SP 'insertar_unidad_venta' y captura la PK generada
                return await _repository.CreateAsync(unidad);
            }
            catch (Exception ex)
            {
                // Captura RAISE EXCEPTION del SP (ej: nombre no permitido en ENUM)
                throw new Exception(ex.Message);
            }
        }

        public async Task ActualizarUnidadVentaAsync(string claveUnidadVenta, UnidadVentaDTO dto)
        {
            if (dto == null || string.IsNullOrWhiteSpace(claveUnidadVenta))
                throw new ArgumentException("La clave y los datos son obligatorios para actualizar.");

            if (string.IsNullOrWhiteSpace(dto.nombreUnidad))
                throw new ArgumentException("El nombre de la unidad es obligatorio.");

            // 🔹 Mapeo DTO → Entidad para actualización
            var unidad = new UnidadVentaEntity
            {
                claveUnidadVenta = claveUnidadVenta.Trim(),
                nombreUnidad = dto.nombreUnidad.Trim().ToUpper(),
                abreviatura = dto.abreviatura.Trim(),
                tipoValor = dto.tipoValor.Trim().ToLower(),
                estado = dto.estado
            };

            try
            {
                await _repository.UpdateAsync(unidad);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public async Task EliminarUnidadVentaAsync(string claveUnidadVenta)
        {
            if (string.IsNullOrWhiteSpace(claveUnidadVenta))
                throw new ArgumentException("La clave de unidad de venta es obligatoria.");

            try
            {
                // Llama al SP 'eliminar_unidad_venta' a través del repositorio
                await _repository.DeleteAsync(claveUnidadVenta);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
    }
}