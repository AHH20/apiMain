using AbarrotesRS.BasedeDatos.Models;
using AbarrotesRS.DTO;
using AbarrotesRS.Repositories.Interface;
using AbarrotesRS.Services.Interface;

namespace AbarrotesRS.Services.Implementations
{
    public class ProveedorService : IProveedorService
    {
        private readonly IProveedorRepository _repository;

        // Inyección del repositorio por constructor
        public ProveedorService(IProveedorRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<ProveedorEntity>> ListarProveedoresAsync()
        {
            return await _repository.GetAllAsync();
        }

        public async Task<ProveedorEntity?> ObtenerPorIdAsync(string claveProveedor)
        {
            if (string.IsNullOrWhiteSpace(claveProveedor)) return null;
            return await _repository.GetByIdAsync(claveProveedor);
        }
        public async Task<List<ProveedorResponseDTO>> ObtenerProveedoresAsync()
        {
            return await _repository.GetProveedoresAsync();
        }

        public async Task<ProveedorEntity> RegistrarProveedorAsync(ProveedorCreateDTO dto)
        {
            // 1. Validaciones básicas de campos comunes
            ValidarDatosComunes(dto);

            // 2. Validaciones específicas según el tipo
            ValidarTipoProveedor(dto);

            try
            {
                // Enviamos el DTO plano al repositorio
                return await _repository.CreateAsync(dto);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al registrar el proveedor: {ex.Message}");
            }
        }

        public async Task ActualizarProveedorAsync(string claveProveedor, ProveedorCreateDTO dto)
        {
            if (string.IsNullOrWhiteSpace(claveProveedor))
                throw new ArgumentException("La clave del proveedor es obligatoria para la actualización.");

            if (dto == null)
                throw new ArgumentException("Los datos de actualización no pueden estar vacíos.");

            // Validamos que el teléfono tenga el formato correcto si se envió
            if (!string.IsNullOrWhiteSpace(dto.telefono) && dto.telefono.Length != 10)
                throw new ArgumentException("El teléfono debe tener exactamente 10 dígitos.");

            try
            {
                await _repository.UpdateAsync(claveProveedor, dto);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al actualizar el proveedor: {ex.Message}");
            }
        }

        public async Task EliminarProveedorAsync(string claveProveedor)
        {
            if (string.IsNullOrWhiteSpace(claveProveedor))
                throw new ArgumentException("La clave de proveedor es necesaria para eliminar.");

            try
            {
                await _repository.DeleteAsync(claveProveedor);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al procesar la eliminación: {ex.Message}");
            }
        }

        // --- Métodos Privados de Validación (Clean Code) ---

        private void ValidarDatosComunes(ProveedorCreateDTO dto)
        {
            if (dto == null) throw new ArgumentException("El objeto de proveedor no puede ser nulo.");

            if (string.IsNullOrWhiteSpace(dto.direccion))
                throw new ArgumentException("La dirección es obligatoria.");

            if (string.IsNullOrWhiteSpace(dto.telefono) || dto.telefono.Length != 10)
                throw new ArgumentException("El teléfono es obligatorio y debe tener 10 dígitos.");

            if (string.IsNullOrWhiteSpace(dto.tipo_proveedor))
                throw new ArgumentException("Debe especificar si el tipo es EMPRESA o INDEPENDIENTE.");
        }

        private void ValidarTipoProveedor(ProveedorCreateDTO dto)
        {
            string tipo = dto.tipo_proveedor.ToUpper().Trim();

            if (tipo == "EMPRESA")
            {
                if (string.IsNullOrWhiteSpace(dto.razonSocial))
                    throw new ArgumentException("La Razón Social es obligatoria para empresas.");
                if (string.IsNullOrWhiteSpace(dto.rfc) || dto.rfc.Length < 12)
                    throw new ArgumentException("El RFC es obligatorio y debe ser válido.");
            }
            else if (tipo == "INDEPENDIENTE")
            {
                if (string.IsNullOrWhiteSpace(dto.nombre))
                    throw new ArgumentException("El nombre es obligatorio para proveedores independientes.");
                if (string.IsNullOrWhiteSpace(dto.apellidoPaterno))
                    throw new ArgumentException("El apellido paterno es obligatorio.");
                if (string.IsNullOrWhiteSpace(dto.tipoServicio))
                    throw new ArgumentException("El tipo de servicio es obligatorio.");
            }
            else
            {
                throw new ArgumentException("El tipo de proveedor enviado no es válido.");
            }
        }
    }
}