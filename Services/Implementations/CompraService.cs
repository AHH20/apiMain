using AbarrotesRS.BasedeDatos.Models;
using AbarrotesRS.DTO;
using AbarrotesRS.Repositories.Interface;
using AbarrotesRS.Services.Interface;

namespace AbarrotesRS.Services.Implementations
{
    public class CompraService : ICompraService
    {
        private readonly ICompraRepository _repository;

        public CompraService(ICompraRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<CompraEntity>> ListarComprasAsync()
        {
            return await _repository.GetAllAsync();
        }

        public async Task<CompraEntity?> ObtenerPorIdAsync(string claveCompra)
        {
            if (string.IsNullOrWhiteSpace(claveCompra)) return null;
            return await _repository.GetByIdAsync(claveCompra);
        }

        public async Task<bool> RegistrarCompraAsync(CompraCreateDTO dto)
        {
            // 1. Limpieza y Normalización de datos (Cadenas vacías a NULL)
            SanitizarDatos(dto);

            // 2. Validaciones básicas de campos comunes
            ValidarDatosComunes(dto);

            // 3. Validaciones específicas según el tipo (Pedido o Directa)
            ValidarTipoCompra(dto);

            try
            {
                return await _repository.CreateAsync(dto);
            }
            catch (Exception ex)
            {
                // Captura los RAISE EXCEPTION del Store Procedure
                throw new Exception($"Error en la base de datos al registrar compra: {ex.Message}");
            }
        }

        public async Task ActualizarCompraAsync(string claveCompra, CompraCreateDTO dto)
        {
            if (string.IsNullOrWhiteSpace(claveCompra))
                throw new ArgumentException("La clave de compra es obligatoria.");

            try
            {
                await _repository.UpdateAsync(claveCompra, dto);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al actualizar la compra: {ex.Message}");
            }
        }

        public async Task EliminarCompraAsync(string claveCompra)
        {
            if (string.IsNullOrWhiteSpace(claveCompra))
                throw new ArgumentException("La clave de compra es necesaria para eliminar.");

            try
            {
                await _repository.DeleteAsync(claveCompra);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al eliminar la compra: {ex.Message}");
            }
        }

        // --- Métodos Privados de Validación y Limpieza (Clean Code) ---

        private void SanitizarDatos(CompraCreateDTO dto)
        {
            if (dto == null) return;

            // Convertir cualquier string vacío o con espacios en null real
            dto.tipo_compra = dto.tipo_compra?.Trim();
            dto.forma_pago = dto.forma_pago?.Trim();
            dto.ClaveEmpleado = dto.ClaveEmpleado?.Trim();

            dto.folio = string.IsNullOrWhiteSpace(dto.folio) ? null : dto.folio.Trim();
            dto.factura_proveedor = string.IsNullOrWhiteSpace(dto.factura_proveedor) ? null : dto.factura_proveedor.Trim();
            dto.referencia_pago = string.IsNullOrWhiteSpace(dto.referencia_pago) ? null : dto.referencia_pago.Trim();
            dto.documento_referencia = string.IsNullOrWhiteSpace(dto.documento_referencia) ? null : dto.documento_referencia.Trim();
            dto.origen = string.IsNullOrWhiteSpace(dto.origen) ? null : dto.origen.Trim();
            dto.claveEntrega = string.IsNullOrWhiteSpace(dto.claveEntrega) ? null : dto.claveEntrega.Trim();
            dto.estado_cumplimiento = string.IsNullOrWhiteSpace(dto.estado_cumplimiento) ? null : dto.estado_cumplimiento.Trim();
            dto.estado_operativo = string.IsNullOrWhiteSpace(dto.estado_operativo) ? null : dto.estado_operativo.Trim();
        }

        private void ValidarDatosComunes(CompraCreateDTO dto)
        {
            if (dto == null) throw new ArgumentException("El objeto de compra no puede ser nulo.");

            if (dto.total <= 0)
                throw new ArgumentException("El total de la compra debe ser mayor a cero.");

            if (string.IsNullOrWhiteSpace(dto.tipo_compra))
                throw new ArgumentException("El tipo de compra (Pedido/Directa) es obligatorio.");

            if (string.IsNullOrWhiteSpace(dto.ClaveEmpleado))
                throw new ArgumentException("La clave del empleado que realiza la compra es obligatoria.");
        }

        private void ValidarTipoCompra(CompraCreateDTO dto)
        {
            string tipo = dto.tipo_compra.ToUpper().Trim();

            if (tipo == "PEDIDO")
            {
                if (string.IsNullOrWhiteSpace(dto.claveEntrega))
                    throw new ArgumentException("Para compras de tipo Pedido, la clave de entrega es obligatoria.");

                if (string.IsNullOrWhiteSpace(dto.estado_cumplimiento) || string.IsNullOrWhiteSpace(dto.estado_operativo))
                    throw new ArgumentException("Los estados de cumplimiento y operativo son obligatorios para Pedidos.");
            }
            else if (tipo == "DIRECTA")
            {
                if (string.IsNullOrWhiteSpace(dto.origen))
                    throw new ArgumentException("El campo origen (Mercado/Centro Comercial) es obligatorio para compras directas.");

                if (!string.IsNullOrEmpty(dto.claveEntrega))
                    throw new ArgumentException("Las compras directas no pueden tener una clave de entrega asociada.");
            }
            else
            {
                throw new ArgumentException("Tipo de compra no válido. Use 'Pedido' o 'Directa'.");
            }
        }
    }
}