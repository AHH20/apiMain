using AbarrotesRS.BasedeDatos;
using AbarrotesRS.BasedeDatos.Models;
using AbarrotesRS.DTO;
using AbarrotesRS.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace AbarrotesRS.Repositories.Implementations
{
    // AGREGADO: Implementación del contrato IEquivalenciaRepository
    public class EquivalenciaUnidadRepository : IEquivalenciaUnidadRepository
    {
        private readonly ArsContext _context;

        public EquivalenciaUnidadRepository(ArsContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<EquivalenciaUnidadCreateDTO>> GetAllAsync()
        {
            return await _context.EquivalenciasUnidad
                .Select(e => new EquivalenciaUnidadCreateDTO
                {
                    claveProducto = e.claveProducto,
                    claveUnidadCompra = e.claveUnidadCompra,
                    factor_conversion = e.factor_conversion,
                    unidad_base = e.unidad_base
                }).ToListAsync();
        }

        public async Task<EquivalenciaUnidadEntity?> GetByIdAsync(string claveProducto, string claveUnidadCompra)
        {
            return await _context.EquivalenciasUnidad
                .FirstOrDefaultAsync(e => e.claveProducto == claveProducto
                                     && e.claveUnidadCompra == claveUnidadCompra);
        }

        public async Task<EquivalenciaUnidadEntity> CreateAsync(EquivalenciaUnidadCreateDTO dto)
        {
            var sql = "CALL insertar_equivalencia_unidad(@p0, @p1, @p2, @p3::nombre_unidad_enum)";

            await _context.Database.ExecuteSqlRawAsync(sql,
                dto.claveProducto,
                dto.claveUnidadCompra,
                dto.factor_conversion,
                dto.unidad_base);

            // Retornamos la entidad creada buscándola en la DB
            var result = await GetByIdAsync(dto.claveProducto, dto.claveUnidadCompra);
            return result!;
        }

        public async Task UpdateAsync(string claveProducto, string claveUnidadCompra, EquivalenciaUnidadDTO dto)
        {
            var entity = await GetByIdAsync(claveProducto, claveUnidadCompra);
            if (entity != null)
            {
                entity.factor_conversion = dto.factor_conversion;
                entity.unidad_base = dto.unidad_base;
                await _context.SaveChangesAsync();
            }
        }

        public async Task DeleteAsync(string claveProducto, string claveUnidadCompra)
        {
            var entity = await GetByIdAsync(claveProducto, claveUnidadCompra);
            if (entity != null)
            {
                _context.EquivalenciasUnidad.Remove(entity);
                await _context.SaveChangesAsync();
            }
        }
    }
}