using AbarrotesRS.BasedeDatos;
using AbarrotesRS.BasedeDatos.Models;
using AbarrotesRS.DTO;
using AbarrotesRS.Repositories.Interface;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using System.Data;

namespace AbarrotesRS.Repositories
{
    public class ProveedorRepository : IProveedorRepository
    {
        private readonly ArsContext _context;

        public ProveedorRepository(ArsContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<ProveedorEntity>> GetAllAsync()
        {
            // Nota: Aquí podrías necesitar Includes si quieres traer datos de Empresas/Independientes
            return await _context.Proveedores.ToListAsync();
        }

        public async Task<ProveedorEntity?> GetByIdAsync(string idProveedor)
        {
            return await _context.Proveedores
                .FirstOrDefaultAsync(p => p.claveProveedor == idProveedor);
        }

        public async Task<List<ProveedorResponseDTO>> GetProveedoresAsync()
        {
            var proveedores = await _context.Proveedores.ToListAsync();
            var resultado = new List<ProveedorResponseDTO>();

            foreach (var p in proveedores)
            {
                var dto = new ProveedorResponseDTO
                {
                    claveProveedor = p.claveProveedor,
                    direccion = p.direccion,
                    telefono = p.telefono,
                    tipo_proveedor = p.tipo_proveedor
                };

                var empresa = await _context.Empresas
                    .FirstOrDefaultAsync(e => e.claveProveedor == p.claveProveedor);

                if (empresa != null)
                {
                    dto.razonSocial = empresa.razonSocial;
                    dto.rfc = empresa.rfc;
                }

                var independiente = await _context.Independientes
                    .FirstOrDefaultAsync(i => i.claveProveedor == p.claveProveedor);

                if (independiente != null)
                {
                    dto.nombre = independiente.nombre;
                    dto.apellidoPaterno = independiente.apellidoPaterno;
                    dto.apellidoMaterno = independiente.apellidoMaterno;
                    dto.tipoServicio = independiente.tipoServicio;
                }

                resultado.Add(dto);
            }

            return resultado;
        }

        public async Task<ProveedorEntity> CreateAsync(ProveedorCreateDTO dto)
        {
            // 1. El parámetro de salida (ya lo tenías bien)
            var parameterClave = new NpgsqlParameter("p_nueva_clave", NpgsqlTypes.NpgsqlDbType.Varchar)
            {
                Direction = ParameterDirection.InputOutput,
                Value = DBNull.Value,
                Size = 18
            };

            // 2. Creamos los parámetros con su tipo de dato EXPLÍCITO
            // Esto es lo que evita el error de "store type mapping"
            var pDireccion = new NpgsqlParameter("p0", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = (object)dto.direccion ?? DBNull.Value };
            var pTipo = new NpgsqlParameter("p1", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = (object)dto.tipo_proveedor ?? DBNull.Value };
            var pTel = new NpgsqlParameter("p2", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = (object)dto.telefono ?? DBNull.Value };
            var pRazon = new NpgsqlParameter("p3", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = (object)dto.razonSocial ?? DBNull.Value };
            var pRfc = new NpgsqlParameter("p4", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = (object)dto.rfc ?? DBNull.Value };
            var pNom = new NpgsqlParameter("p5", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = (object)dto.nombre ?? DBNull.Value };
            var pPat = new NpgsqlParameter("p6", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = (object)dto.apellidoPaterno ?? DBNull.Value };
            var pMat = new NpgsqlParameter("p7", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = (object)dto.apellidoMaterno ?? DBNull.Value };
            var pServ = new NpgsqlParameter("p8", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = (object)dto.tipoServicio ?? DBNull.Value };
            var pEst = new NpgsqlParameter("p9", NpgsqlTypes.NpgsqlDbType.Boolean) { Value = dto.estado };

            // 3. Ejecutamos usando los nombres de los parámetros
            await _context.Database.ExecuteSqlRawAsync(
                "CALL insertar_proveedor(@p0, @p1, @p2, @p3, @p4, @p5, @p6, @p7, @p8, @p9, @p_nueva_clave)",
                pDireccion, pTipo, pTel, pRazon, pRfc, pNom, pPat, pMat, pServ, pEst, parameterClave
            );

            return new ProveedorEntity
            {
                claveProveedor = parameterClave.Value.ToString(),
                direccion = dto.direccion,
                tipo_proveedor = dto.tipo_proveedor
            };
        }
        public async Task UpdateAsync(string claveUrl, ProveedorCreateDTO dto)
        {
            // 1. Definimos los parámetros con NpgsqlDbType explícito para evitar el error de mapping
            var parameters = new[]
            {
        new NpgsqlParameter("p0", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = claveUrl }, // Clave de la URL
        new NpgsqlParameter("p1", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = (object)dto.direccion ?? DBNull.Value },
        new NpgsqlParameter("p2", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = (object)dto.telefono ?? DBNull.Value },
        new NpgsqlParameter("p3", NpgsqlTypes.NpgsqlDbType.Boolean) { Value = (object)dto.estado ?? DBNull.Value },
        new NpgsqlParameter("p4", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = (object)dto.tipo_proveedor ?? DBNull.Value },
        new NpgsqlParameter("p5", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = (object)dto.razonSocial ?? DBNull.Value },
        new NpgsqlParameter("p6", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = (object)dto.rfc ?? DBNull.Value },
        new NpgsqlParameter("p7", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = (object)dto.nombre ?? DBNull.Value },
        new NpgsqlParameter("p8", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = (object)dto.apellidoPaterno ?? DBNull.Value },
        new NpgsqlParameter("p9", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = (object)dto.apellidoMaterno ?? DBNull.Value },
        new NpgsqlParameter("p10", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = (object)dto.tipoServicio ?? DBNull.Value }
    };

            // 2. Ejecutamos el CALL usando los nombres de los parámetros (@p0, @p1, etc.)
            await _context.Database.ExecuteSqlRawAsync(
                "CALL actualizar_proveedor(@p0, @p1, @p2, @p3, @p4, @p5, @p6, @p7, @p8, @p9, @p10)",
                parameters
            );
        }
        public async Task DeleteAsync(string idProveedor)
        {
            await _context.Database.ExecuteSqlRawAsync(
                "CALL eliminar_proveedor({0})",
                idProveedor
            );
        }
    }
}