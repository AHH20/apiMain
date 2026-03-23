using AbarrotesRS.BasedeDatos;
using AbarrotesRS.BasedeDatos.Models;
using AbarrotesRS.DTO;
using AbarrotesRS.Repositories.Interface;
using Microsoft.EntityFrameworkCore;

namespace AbarrotesRS.Repositories
{
    public class CompraRepository : ICompraRepository
    {
        private readonly ArsContext _context;

        public CompraRepository(ArsContext context)
        {
            _context = context;
        }

        public async Task<bool> CreateAsync(CompraCreateDTO dto)
        {
            // Ejecutamos el procedimiento almacenado pasando los parámetros en el orden exacto
            // Los campos que no apliquen según el tipo de compra irán como NULL
            var result = await _context.Database.ExecuteSqlRawAsync(
                "CALL registrar_compra({0}, {1}, {2}, {3}, {4}, {5}, {6}, {7}, {8}, {9}, {10}, {11})",
                dto.tipo_compra,          // p_tipo_compra
                dto.total,                // p_total
                dto.forma_pago,           // p_forma_pago
                dto.ClaveEmpleado,        // p_claveEmpleado
                dto.folio,                // p_folio (opcional para Pedido)
                dto.factura_proveedor,    // p_factura_proveedor (opcional para Pedido)
                dto.referencia_pago,      // p_referencia_pago (opcional para Directa)
                dto.documento_referencia, // p_documento_referencia (opcional para Directa)
                dto.origen,               // p_origen (obligatorio para Directa)
                dto.claveEntrega,         // p_claveEntrega (obligatorio para Pedido)
                dto.estado_cumplimiento,  // p_estado_cumplimiento (Pedido)
                dto.estado_operativo      // p_estado_operativo (Pedido)
            );

            // ExecuteSqlRawAsync devuelve el número de filas afectadas
            return result >= 0;
        }

        public async Task<IEnumerable<CompraEntity>> GetAllAsync()
        {
            return await _context.Compras
                .Include(c => c.Empleado)
                .Include(c => c.CompraPedido)
                .Include(c => c.CompraDirecta)
                .OrderByDescending(c => c.fecha_compra)
                .ToListAsync();
        }

        public async Task<CompraEntity?> GetByIdAsync(string claveCompra)
        {
            return await _context.Compras
                .Include(c => c.Empleado)
                .Include(c => c.CompraPedido)
                .Include(c => c.CompraDirecta)
                .FirstOrDefaultAsync(c => c.ClaveCompra == claveCompra);
        }

        public async Task UpdateAsync(string claveCompra, CompraCreateDTO compraDto)
        {
            // Nota: Usualmente las compras no se actualizan mediante este SP, 
            // pero podrías implementar lógica de edición aquí si fuera necesario.
            throw new NotImplementedException("La actualización de compras se maneja por procesos específicos.");
        }

        public async Task DeleteAsync(string claveCompra)
        {
            var compra = await _context.Compras.FindAsync(claveCompra);
            if (compra != null)
            {
                _context.Compras.Remove(compra);
                await _context.SaveChangesAsync();
            }
        }
    }
}