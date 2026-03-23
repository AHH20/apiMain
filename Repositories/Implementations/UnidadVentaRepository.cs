using AbarrotesRS.BasedeDatos;
using AbarrotesRS.BasedeDatos.Models;
using AbarrotesRS.Repositories.Interface;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using System.Data;

namespace AbarrotesRS.Repositories
{
    public class UnidadVentaRepository : IUnidadVentaRepository
    {
        private readonly ArsContext _context;

        public UnidadVentaRepository(ArsContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<UnidadVentaEntity>> GetAllAsync()
        {
            return await _context.UnidadVentas.ToListAsync();
        }

        public async Task<UnidadVentaEntity?> GetByIdAsync(string claveUnidadVenta)
        {
            return await _context.UnidadVentas
                .FirstOrDefaultAsync(u => u.claveUnidadVenta == claveUnidadVenta);
        }

        public async Task<UnidadVentaEntity> CreateAsync(UnidadVentaEntity unidadVenta)
        {
            // 1. Parámetro de salida/entrada para capturar la PK generada (p_nueva_clave)
            var parameterClave = new NpgsqlParameter
            {
                ParameterName = "p_nueva_clave",
                NpgsqlDbType = NpgsqlTypes.NpgsqlDbType.Varchar,
                Size = 18,
                Direction = ParameterDirection.InputOutput,
                Value = DBNull.Value
            };

            // 2. Ejecución del procedimiento corregido: insertar_unidad_venta
            // IMPORTANTE: Cambiamos unidadVenta.tipoStock por unidadVenta.tipoValor 
            // para que coincida con tu SP.
            await _context.Database.ExecuteSqlRawAsync(
                "CALL insertar_unidad_venta({0}, {1}, {2}, {3}, {4})",
                unidadVenta.nombreUnidad, // p_nombreUnidad
                unidadVenta.abreviatura,  // p_abreviatura
                unidadVenta.tipoValor,    // p_tipoValor (en el SP)
                unidadVenta.estado,       // p_estado
                parameterClave            // p_nueva_clave (INOUT)
            );

            // 3. Recuperamos la clave generada y la asignamos a la entidad
            if (parameterClave.Value != DBNull.Value)
            {
                unidadVenta.claveUnidadVenta = parameterClave.Value.ToString();
            }

            return unidadVenta;
        }

        public async Task UpdateAsync(UnidadVentaEntity unidadVenta)
        {
            _context.Entry(unidadVenta).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(string claveUnidadVenta)
        {
            // Ejecución del procedimiento de eliminación
            await _context.Database.ExecuteSqlRawAsync(
                "CALL eliminar_unidad_venta({0})",
                claveUnidadVenta
            );
        }
    }
}