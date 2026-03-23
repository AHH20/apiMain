using AbarrotesRS.BasedeDatos;
using AbarrotesRS.BasedeDatos.Models;
using AbarrotesRS.Models;
using AbarrotesRS.Repositories.Interface;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using System.Data;

namespace AbarrotesRS.Repositories.Implementations
{
    public class ProductoRepository : IProductoRepository
    {
        private readonly ArsContext _context;

        public ProductoRepository(ArsContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<ProductoEntity>> GetAllAsync()
        {
            return await _context.Productos
                .Include(p => p.Categoria)
                .Include(p => p.Proveedor)
                .Include(p => p.UnidadMedida)
                .ToListAsync();
        }

        public async Task<ProductoEntity?> GetByIdAsync(string clave)
        {
            return await _context.Productos
                .Include(p => p.Categoria)
                .Include(p => p.Proveedor)
                .Include(p => p.UnidadMedida)
                .FirstOrDefaultAsync(p => p.claveProducto == clave);
        }

        public async Task<ProductoEntity> CreateAsync(ProductoDTO p)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                var parameterClave = new NpgsqlParameter("p_claveProducto", NpgsqlTypes.NpgsqlDbType.Varchar, 18)
                {
                    Direction = ParameterDirection.InputOutput,
                    Value = DBNull.Value
                };

                var p0 = new NpgsqlParameter("p0", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = (object)p.nombre ?? DBNull.Value };
                var p1 = new NpgsqlParameter("p1", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = (object)p.descripcion ?? DBNull.Value };
                var p2 = new NpgsqlParameter("p2", NpgsqlTypes.NpgsqlDbType.Numeric) { Value = p.precio };
                var p3 = new NpgsqlParameter("p3", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = (object)p.codigo_barras ?? DBNull.Value };
                var p4 = new NpgsqlParameter("p4", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = (object)p.tipo_producto ?? DBNull.Value };
                var p5 = new NpgsqlParameter("p5", NpgsqlTypes.NpgsqlDbType.Numeric) { Value = p.cantidad };
                var p6 = new NpgsqlParameter("p6", NpgsqlTypes.NpgsqlDbType.Boolean) { Value = p.caducidad };
                var p7 = new NpgsqlParameter("p7", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = (object)p.claveCategoria ?? DBNull.Value };
                var p8 = new NpgsqlParameter("p8", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = (object)p.claveUnidadMedida ?? DBNull.Value };
                var p9 = new NpgsqlParameter("p9", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = (object)p.claveUnidadVenta ?? DBNull.Value };
                var p10 = new NpgsqlParameter("p10", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = (object)p.claveProveedor ?? DBNull.Value };
                var p11 = new NpgsqlParameter("p11", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = (object)p.presentacion ?? DBNull.Value };
                var p12 = new NpgsqlParameter("p12", NpgsqlTypes.NpgsqlDbType.Text) { Value = (object)p.ImagenUrl ?? DBNull.Value };
                var p13 = new NpgsqlParameter("p13", NpgsqlTypes.NpgsqlDbType.Numeric) { Value = p.margen_ganancia };
                var p14 = new NpgsqlParameter("p14", NpgsqlTypes.NpgsqlDbType.Numeric) { Value = (object)p.precio_venta ?? DBNull.Value };
                var p15 = new NpgsqlParameter("p15", NpgsqlTypes.NpgsqlDbType.Boolean) { Value = p.estado };

                _context.ChangeTracker.Clear();

                await _context.Database.ExecuteSqlRawAsync(
                    @"CALL public.""insertar_producto""(@p0, @p1, @p2, @p3, @p4, @p5, @p6, @p7, @p8, @p9, @p10, @p11, @p12, @p13, @p14, @p15, @p_claveProducto)",
                    p0, p1, p2, p3, p4, p5, p6, p7, p8, p9, p10, p11, p12, p13, p14, p15, parameterClave
                );

                await transaction.CommitAsync();

                return new ProductoEntity
                {
                    claveProducto = parameterClave.Value.ToString(),
                    nombre = p.nombre,
                    descripcion = p.descripcion,
                    precio = p.precio,
                    codigo_barras = p.codigo_barras,
                    tipo_producto = p.tipo_producto,
                    cantidad = p.cantidad,
                    caducidad = p.caducidad,
                    claveCategoria = p.claveCategoria,
                    claveUnidadMedida = p.claveUnidadMedida,
                    claveUnidadVenta = p.claveUnidadVenta,
                    claveProveedor = p.claveProveedor,
                    margen_ganancia = p.margen_ganancia,
                    precio_venta = p.precio_venta,
                    Imagen = p.ImagenUrl,
                    estado = p.estado
                };
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                throw new Exception($"Error en CreateAsync: {ex.Message}", ex);
            }
        }

        public async Task UpdateAsync(string clave, ProductoDTO p)
        {
            var parameters = new[]
            {
                new NpgsqlParameter("p_claveProducto",    NpgsqlTypes.NpgsqlDbType.Varchar) { Value = clave },
                new NpgsqlParameter("p_nombre",           NpgsqlTypes.NpgsqlDbType.Varchar) { Value = p.nombre },
                new NpgsqlParameter("p_descripcion",      NpgsqlTypes.NpgsqlDbType.Varchar) { Value = (object)p.descripcion   ?? DBNull.Value },
                new NpgsqlParameter("p_precio_costo",     NpgsqlTypes.NpgsqlDbType.Numeric) { Value = p.precio },
                new NpgsqlParameter("p_margen_ganancia",  NpgsqlTypes.NpgsqlDbType.Numeric) { Value = p.margen_ganancia },
                new NpgsqlParameter("p_precio_venta",     NpgsqlTypes.NpgsqlDbType.Numeric) { Value = (object)p.precio_venta  ?? DBNull.Value },
                new NpgsqlParameter("p_codigo_barras",    NpgsqlTypes.NpgsqlDbType.Varchar) { Value = (object)p.codigo_barras ?? DBNull.Value },
                new NpgsqlParameter("p_claveCategoria",   NpgsqlTypes.NpgsqlDbType.Varchar) { Value = p.claveCategoria },
                new NpgsqlParameter("p_claveUnidadMedida",NpgsqlTypes.NpgsqlDbType.Varchar) { Value = p.claveUnidadMedida },
                new NpgsqlParameter("p_claveUnidadVenta", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = p.claveUnidadVenta },
                new NpgsqlParameter("p_estado",           NpgsqlTypes.NpgsqlDbType.Boolean) { Value = p.estado },
                new NpgsqlParameter("p_imagen",           NpgsqlTypes.NpgsqlDbType.Text)    { Value = (object)p.ImagenUrl     ?? DBNull.Value }, // ✅ corregido
                new NpgsqlParameter("p_cantidad",         NpgsqlTypes.NpgsqlDbType.Numeric) { Value = p.cantidad },                              // ✅ nuevo
                new NpgsqlParameter("p_presentacion",     NpgsqlTypes.NpgsqlDbType.Varchar) { Value = (object)p.presentacion  ?? DBNull.Value }
            };

            try
            {
                await _context.Database.ExecuteSqlRawAsync(
                    @"CALL actualizar_producto(
                        @p_claveProducto,
                        @p_nombre,
                        @p_descripcion,
                        @p_precio_costo,
                        @p_margen_ganancia,
                        @p_precio_venta,
                        @p_codigo_barras,
                        @p_claveCategoria,
                        @p_claveUnidadMedida,
                        @p_claveUnidadVenta,
                        @p_estado,
                        @p_imagen,
                        @p_cantidad,
                        @p_presentacion)",
                    parameters);

                Console.WriteLine($"[ÉXITO] Producto {clave} actualizado.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] Falló la actualización del producto {clave}: {ex.Message}");
                throw;
            }
        }

        public async Task DeleteAsync(string clave)
        {
            var parameter = new NpgsqlParameter("p_claveProducto", NpgsqlTypes.NpgsqlDbType.Varchar)
            {
                Value = clave
            };

            try
            {
                await _context.Database.ExecuteSqlRawAsync(
                    "CALL eliminar_producto(@p_claveProducto)",
                    parameter);

                Console.WriteLine($"[SISTEMA] Proceso de eliminación/desactivación completado para: {clave}");
            }
            catch (NpgsqlException ex)
            {
                Console.WriteLine($"[ERROR DB] {ex.Message}");
                throw new Exception($"No se pudo procesar la eliminación: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR GENERAL] {ex.Message}");
                throw;
            }
        }
    }
}