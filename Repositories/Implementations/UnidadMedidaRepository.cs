using AbarrotesRS.BasedeDatos;
using AbarrotesRS.BasedeDatos.Models;
using AbarrotesRS.Repositories.Interface; // Referencia a tu namespace de interfaces
using Microsoft.EntityFrameworkCore;
using Npgsql;
using System.Data;

namespace AbarrotesRS.Repositories
{
    public class UnidadMedidaRepository : IUnidadMedidaRepository
    {
        private readonly ArsContext _context;

        public UnidadMedidaRepository(ArsContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<UnidadMedidaEntity>> GetAllAsync()
        {
            return await _context.UnidadMedidas.ToListAsync();
        }

        public async Task<UnidadMedidaEntity?> GetByIdAsync(string claveUnidad)
        {
            return await _context.UnidadMedidas
                .FirstOrDefaultAsync(u => u.claveUnidad == claveUnidad);
        }

        public async Task<UnidadMedidaEntity> CreateAsync(UnidadMedidaEntity unidadMedida)
        {
            // 1. Creamos el parámetro de salida para la clave
            var parameterClave = new NpgsqlParameter
            {
                ParameterName = "p_nueva_clave",
                NpgsqlDbType = NpgsqlTypes.NpgsqlDbType.Varchar,
                Size = 18,
                Direction = ParameterDirection.InputOutput, // Necesario para INOUT en Postgres
                Value = DBNull.Value
            };

            // 2. Ejecutamos el CALL incluyendo el quinto parámetro {4}
            await _context.Database.ExecuteSqlRawAsync(
                "CALL insertar_unidad_medida({0}, {1}, {2}, {3}, {4})",
                unidadMedida.nombreUnidad,
                unidadMedida.abreviatura,
                unidadMedida.tipoStock,
                unidadMedida.estado,
                parameterClave // <--- El parámetro {4}
            );

            // 3. Asignamos el valor que Postgres devolvió a nuestra entidad
            if (parameterClave.Value != DBNull.Value)
            {
                unidadMedida.claveUnidad = parameterClave.Value.ToString();
            }

            return unidadMedida;
        }

        public async Task UpdateAsync(UnidadMedidaEntity unidadMedida)
        {
            _context.Entry(unidadMedida).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(string claveUnidad)
        {
            await _context.Database.ExecuteSqlRawAsync(
                "CALL eliminar_unidad_medida({0})",
                claveUnidad
            );
        }
    }
}

