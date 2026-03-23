using AbarrotesRS.BasedeDatos;
using AbarrotesRS.DTO;
using AbarrotesRS.Models;
using AbarrotesRS.Repositories.Interface;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using System.Data;

namespace AbarrotesRS.Repositories.Implementations
{
    public class PedidoRepository : IPedidoRepository
    {
        private readonly ArsContext _context;

        public PedidoRepository(ArsContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<PedidoEntity>> GetAllAsync()
        {
            return await _context.Pedidos
                .Include(p => p.Detalles)
                .ToListAsync();
        }

        public async Task<PedidoEntity?> GetByIdAsync(string clavePedido)
        {
            return await _context.Pedidos
                .Include(p => p.Detalles)
                .FirstOrDefaultAsync(p => p.ClavePedido == clavePedido);
        }

        public async Task<PedidoEntity> CreateAsync(PedidoDTO dto)
        {
            using var conn = (NpgsqlConnection)_context.Database.GetDbConnection();

            if (conn.State != System.Data.ConnectionState.Open)
                await conn.OpenAsync();

            using var cmd = new NpgsqlCommand("CALL insertar_pedido(@p_fecha_pedido, @p_estado, @p_observaciones, @p_claveEmpleado, @p_claveProveedor, @p_tipo_pedido, @p_total, @p_nueva_clave)", conn);

            cmd.Parameters.Add(new NpgsqlParameter("p_fecha_pedido", NpgsqlTypes.NpgsqlDbType.Timestamp)
            { Value = dto.fecha_pedido });

            cmd.Parameters.Add(new NpgsqlParameter("p_estado", NpgsqlTypes.NpgsqlDbType.Varchar)
            { Value = (object?)dto.estado ?? DBNull.Value });

            cmd.Parameters.Add(new NpgsqlParameter("p_observaciones", NpgsqlTypes.NpgsqlDbType.Varchar)
            { Value = (object?)dto.observaciones ?? DBNull.Value });

            cmd.Parameters.Add(new NpgsqlParameter("p_claveEmpleado", NpgsqlTypes.NpgsqlDbType.Varchar)
            { Value = (object?)dto.ClaveEmpleado ?? DBNull.Value });

            cmd.Parameters.Add(new NpgsqlParameter("p_claveProveedor", NpgsqlTypes.NpgsqlDbType.Varchar)
            { Value = (object?)dto.ClaveProveedor ?? DBNull.Value });

            // ENUM: se manda como Unknown para que Postgres haga el cast automático
            cmd.Parameters.Add(new NpgsqlParameter("p_tipo_pedido", NpgsqlTypes.NpgsqlDbType.Unknown)
            { Value = (object?)dto.tipo_pedido ?? DBNull.Value });

            cmd.Parameters.Add(new NpgsqlParameter("p_total", NpgsqlTypes.NpgsqlDbType.Numeric)
            { Value = dto.total });

            var claveParam = new NpgsqlParameter("p_nueva_clave", NpgsqlTypes.NpgsqlDbType.Varchar)
            {
                Direction = System.Data.ParameterDirection.InputOutput,
                Size = 18,
                Value = DBNull.Value
            };
            cmd.Parameters.Add(claveParam);

            await cmd.ExecuteNonQueryAsync();

            string nuevaClave = claveParam.Value == DBNull.Value
                ? string.Empty
                : (string)claveParam.Value;

            var entity = await _context.Pedidos
                .Include(p => p.Detalles)
                .FirstOrDefaultAsync(p => p.ClavePedido == nuevaClave);

            return entity!;
        }

        /* public async Task<PedidoEntity> CreateAsync(PedidoDTO dto)
        {
            using var conn = (NpgsqlConnection)_context.Database.GetDbConnection();
            await conn.OpenAsync();

            using var cmd = new NpgsqlCommand("CALL insertar_pedido(@p0, @p1, @p2, @p3, @p4, @p5, @p6, @p7)", conn);

            cmd.Parameters.Add(new NpgsqlParameter("p0", NpgsqlTypes.NpgsqlDbType.Timestamp) { Value = dto.fecha_pedido });
            cmd.Parameters.Add(new NpgsqlParameter("p1", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = (object)dto.estado ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter("p2", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = (object)dto.observaciones ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter("p3", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = (object)dto.ClaveEmpleado ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter("p4", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = (object)dto.ClaveProveedor ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter("p5", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = (object)dto.tipo_pedido ?? DBNull.Value });
            cmd.Parameters.Add(new NpgsqlParameter("p6", NpgsqlTypes.NpgsqlDbType.Numeric) { Value = dto.total });

            var claveParam = new NpgsqlParameter("p7", NpgsqlTypes.NpgsqlDbType.Varchar)
            {
                Direction = ParameterDirection.InputOutput,
                Value = DBNull.Value
            };
            cmd.Parameters.Add(claveParam);

            await cmd.ExecuteNonQueryAsync();

            string nuevaClave = claveParam.Value == DBNull.Value ? string.Empty : (string)claveParam.Value;

            var entity = await _context.Pedidos
                .Include(p => p.Detalles)
                .FirstOrDefaultAsync(p => p.ClavePedido == nuevaClave);

            return entity!;
        } */

        public async Task UpdateAsync(string clavePedido, PedidoDTO pedido)
        {
            var entity = await GetByIdAsync(clavePedido);
            if (entity != null)
            {
                entity.estado = pedido.estado;
                entity.observaciones = pedido.observaciones;
                entity.total = pedido.total;
                await _context.SaveChangesAsync();
            }
        }

        public async Task DeleteAsync(string clavePedido)
        {
            var entity = await GetByIdAsync(clavePedido);
            if (entity != null)
            {
                entity.estado = "Cancelado"; // eliminación lógica
                await _context.SaveChangesAsync();
            }
        }
    }
}
