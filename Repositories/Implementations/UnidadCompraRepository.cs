using AbarrotesRS.BasedeDatos;
using AbarrotesRS.BasedeDatos.Models;
using AbarrotesRS.Repositories.Interface;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using System.Data;

namespace AbarrotesRS.Repositories.Implementations
{
    public class UnidadCompraRepository : IUnidadCompraRepository
    {
        private readonly ArsContext _context;

        public UnidadCompraRepository(ArsContext context)
        {
            _context = context;
        }

        /* Consultar todas las unidades de compra */
        public async Task<IEnumerable<UnidadCompraEntity>> GetAllAsync()
        {
            return await _context.UnidadCompras.ToListAsync();
        }

        /* Consultar por su clave única (varchar 18) */
        public async Task<UnidadCompraEntity?> GetByIdAsync(string claveUnidadCompra)
        {
            return await _context.UnidadCompras
                .FirstOrDefaultAsync(u => u.claveUnidadCompra == claveUnidadCompra);
        }

        /* Insertar mediante el Procedimiento Almacenado con lógica de candados */
        public async Task<UnidadCompraEntity> CreateAsync(UnidadCompraEntity unidadCompra)
        {
            // 1. Configuración del parámetro de salida para la clave generada
            var parameterClave = new NpgsqlParameter
            {
                ParameterName = "p_nueva_clave",
                NpgsqlDbType = NpgsqlTypes.NpgsqlDbType.Varchar,
                Size = 18,
                Direction = ParameterDirection.InputOutput,
                Value = DBNull.Value
            };

            // 2. Ejecución del CALL al procedimiento almacenado
            // Los índices {0} a {4} mapean los argumentos de entrada y el parámetro INOUT
            await _context.Database.ExecuteSqlRawAsync(
                "CALL \"insertar_unidad_compra\"({0}, {1}, {2}, {3}, {4})",
                unidadCompra.nombre_unidad,
                unidadCompra.abreviatura,
                unidadCompra.tipo_stock,
                unidadCompra.estado,
                parameterClave
            );

            // 3. Recuperar el valor generado por la base de datos
            if (parameterClave.Value != DBNull.Value)
            {
                unidadCompra.claveUnidadCompra = parameterClave.Value.ToString();
            }

            return unidadCompra;
        }

        /* Actualizar registro existente */
        public async Task UpdateAsync(UnidadCompraEntity unidadCompra)
        {
            _context.Entry(unidadCompra).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }

        /* Eliminar registro por clave */
        public async Task DeleteAsync(string claveUnidadCompra)
        {
            // Nota: Se asume que existe un SP de eliminación para mantener la consistencia
            await _context.Database.ExecuteSqlRawAsync(
                "CALL \"eliminar_unidad_compra\"({0})",
                claveUnidadCompra
            );
        }
    }
}