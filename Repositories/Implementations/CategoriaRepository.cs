using AbarrotesRS.BasedeDatos;
using AbarrotesRS.BasedeDatos.Models;
using AbarrotesRS.Models;
using AbarrotesRS.Repositories.Interface;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using System.Data;

namespace AbarrotesRS.Repositories.Implementations
{
    public class CategoriaRepository : ICategoriaRepository
    {
        private readonly ArsContext _context;

        public CategoriaRepository(ArsContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<CategoriaEntity>> GetAllAsync()
        {
            return await _context.Categorias.ToListAsync();
        }

        public async Task<CategoriaEntity?> GetByIdAsync(string clave)
        {
            return await _context.Categorias
                .FirstOrDefaultAsync(c => c.claveCategoria == clave);
        }

        public async Task<CategoriaEntity> CreateAsync(CategoriaEntity categoria)
        {
            var parameterClave = new NpgsqlParameter
            {
                ParameterName = "p_nueva_clave",
                NpgsqlDbType = NpgsqlTypes.NpgsqlDbType.Varchar,
                Size = 18,
                Direction = ParameterDirection.InputOutput,
                Value = DBNull.Value
            };

            // Agregamos tipado explícito para evitar errores de mapeo
            await _context.Database.ExecuteSqlRawAsync(
                "CALL insertar_categoria({0}, {1}, {2})",
                categoria.nombre,
                (object)categoria.descripcion ?? DBNull.Value,
                parameterClave
            );

            if (parameterClave.Value != DBNull.Value)
            {
                categoria.claveCategoria = parameterClave.Value.ToString();
            }

            return categoria;
        }

        public async Task UpdateAsync(string clave, CategoriaEntity categoria)
        {
            // CAMBIO IMPORTANTE: Llamamos al SP para que coincida con tu arquitectura
            await _context.Database.ExecuteSqlRawAsync(
                "CALL actualizar_categoria({0}, {1}, {2})",
                clave, // p_claveCategoria
                categoria.nombre, // p_nombre
                (object)categoria.descripcion ?? DBNull.Value // p_descripcion
            );
        }

        public async Task DeleteAsync(string clave)
        {
            await _context.Database.ExecuteSqlRawAsync(
                "CALL eliminar_categoria({0})",
                clave
            );
        }
    }
}