
using AbarrotesRS.Models;
using AbarrotesRS.BasedeDatos;
using Microsoft.EntityFrameworkCore;
using Npgsql;

using AbarrotesRS.Interfaces;

namespace AbarrotesRS.Repositories

{
    public class EntregaRepository : IEntregaRepository
    {
        private readonly ArsContext _context;

        public EntregaRepository(ArsContext context)
        {
            _context = context;
        }

        // 1. GET ALL
        public async Task<IEnumerable<EntregaEntity>> GetAllAsync()
        {
            return await _context.Entregas.ToListAsync();
        }

        // 2. GET BY ID (ClaveEntrega)
        public async Task<EntregaEntity?> GetByClaveAsync(string claveEntrega)
        {
            return await _context.Entregas
                .FirstOrDefaultAsync(e => e.claveEntrega == claveEntrega);
        }

        // 3. CREATE (Usando Store Procedure)
        public async Task<EntregaEntity> CreateAsync(EntregaEntity entrega)
        {
            try
            {
                var pTotal = new NpgsqlParameter("p_total", entrega.total);
                var pDesc = new NpgsqlParameter("p_descripcion", (object)entrega.descripcion ?? DBNull.Value);
                var pTipo = new NpgsqlParameter("p_tipo_entrega", entrega.tipo_entrega);
                var pPedido = new NpgsqlParameter("p_clavePedido", entrega.clavePedido);

                // IMPORTANTE: Asegúrate que el nombre del SP coincida con el de la DB
                await _context.Database.ExecuteSqlRawAsync(
                    "CALL insertar_entrega(@p_total, @p_descripcion, @p_tipo_entrega, @p_clavePedido)",
                    pTotal, pDesc, pTipo, pPedido
                );

                var nuevaEntrega = await GetByPedidoInternalAsync(entrega.clavePedido);
                return nuevaEntrega ?? throw new Exception("La entrega fue creada pero no se pudo recuperar.");
            }
            catch (PostgresException ex)
            {
                throw new Exception($"Error de base de datos: {ex.MessageText}");
            }
        }

        // 4. UPDATE
        public async Task<bool> UpdateAsync(EntregaEntity entrega)
        {
            _context.Entregas.Update(entrega);
            return await _context.SaveChangesAsync() > 0;
        }

        // 5. DELETE
        public async Task<bool> DeleteAsync(string claveEntrega)
        {
            var entrega = await GetByClaveAsync(claveEntrega);
            if (entrega == null) return false;

            _context.Entregas.Remove(entrega);
            return await _context.SaveChangesAsync() > 0;
        }

        // MÉTODO AUXILIAR PRIVADO
        private async Task<EntregaEntity?> GetByPedidoInternalAsync(string clavePedido)
        {
            return await _context.Entregas
                .FirstOrDefaultAsync(e => e.clavePedido == clavePedido);
        }
    }
}