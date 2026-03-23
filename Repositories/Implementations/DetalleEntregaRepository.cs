using AbarrotesRS.BasedeDatos;
// using AbarrotesRS.BasedeDatos.Context;
using AbarrotesRS.BasedeDatos.Models;
using AbarrotesRS.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using System.Data;

namespace AbarrotesRS.Repositories.Implementations
{
    public class DetalleEntregaRepository : IDetalleEntregaRepository
    {
        private readonly ArsContext _context;

        public DetalleEntregaRepository(ArsContext context)
        {
            _context = context;
        }

        // --- CONSULTAS ---

        public async Task<IEnumerable<DetalleEntregaEntity>> GetByEntregaAsync(string claveEntrega)
        {
            return await _context.DetalleEntrega
                .Where(d => d.claveEntrega == claveEntrega)
                .ToListAsync();
        }

        public async Task<DetalleEntregaEntity?> GetByIdsAsync(
            string claveEntrega, string claveProveedor, string claveProducto,
            string tipo_detalle, bool extra)
        {
            // Buscamos coincidencia exacta en los 5 campos de la PK
            return await _context.DetalleEntrega
                .FirstOrDefaultAsync(d => d.claveEntrega == claveEntrega &&
                                         d.claveProveedor == claveProveedor &&
                                         d.claveProducto == claveProducto &&
                                         d.tipo_detalle == tipo_detalle &&
                                         d.extra == extra);
        }

        // --- OPERACIONES (INSERCIÓN POR SP) ---

        public async Task InsertarDetalleSPAsync(
            string claveEntrega, string claveProveedor, string claveProducto,
            decimal cantidad, double precioUnitario, string? observaciones,
            string claveCompra, string claveUnidadCompra, string tipoDetalle)
        {
            // Creamos los parámetros para el CALL del procedimiento
            var parameters = new[]
            {
                new NpgsqlParameter("p_claveentrega", claveEntrega),
                new NpgsqlParameter("p_claveproveedor", claveProveedor),
                new NpgsqlParameter("p_claveproducto", claveProducto),
                new NpgsqlParameter("p_cantidad", cantidad),
                new NpgsqlParameter("p_preciounitario", precioUnitario),
                new NpgsqlParameter("p_observaciones", (object?)observaciones ?? DBNull.Value),
                new NpgsqlParameter("p_clavecompra", claveCompra),
                new NpgsqlParameter("p_claveunidadcompra", claveUnidadCompra),
                new NpgsqlParameter("p_tipo_detalle", tipoDetalle)
            };

            // Ejecutamos el procedimiento almacenado
            // Si el SP lanza un RAISE EXCEPTION (por ser Compra Directa, etc), 
            // esta línea lanzará una PostgresException que atrapará el Service.
            await _context.Database.ExecuteSqlRawAsync(
                "CALL insertar_detalle_entrega(@p_claveentrega, @p_claveproveedor, @p_claveproducto, @p_cantidad, @p_preciounitario, @p_observaciones, @p_clavecompra, @p_claveunidadcompra, @p_tipo_detalle)",
                parameters);
        }

        // --- ACTUALIZACIÓN Y ELIMINACIÓN ---

        public async Task UpdateAsync(DetalleEntregaEntity detalle)
        {
            _context.DetalleEntrega.Update(detalle);
            await Task.CompletedTask; // EF marca el estado, SaveChanges hace el trabajo
        }

        public async Task DeleteAsync(DetalleEntregaEntity detalle)
        {
            _context.DetalleEntrega.Remove(detalle);
            await Task.CompletedTask;
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}