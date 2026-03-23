using AbarrotesRS.BasedeDatos;
using AbarrotesRS.DTO;
using AbarrotesRS.Models;
using AbarrotesRS.Repositories.Interface;
using Microsoft.EntityFrameworkCore;

namespace AbarrotesRS.Repositories.Implementations
{
    public class DetallePedidoRepository : IDetallePedidoRepository
    {
        private readonly ArsContext _context;

        public DetallePedidoRepository(ArsContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<DetallePedidoCreateDTO>> GetAllAsync()
        {
            return await _context.DetallePedido
                .Select(d => new DetallePedidoCreateDTO
                {
                    ClavePedido = d.Clavepedido,
                    Claveproducto = d.Claveproducto,
                    cantidad = d.cantidad,
                    descripcion = d.descripcion,
                    tipo_detalle = d.tipo_detalle
                }).ToListAsync();
        }

        public async Task<DetallePedidoEntity?> GetByIdAsync(string clavePedido, string claveProducto)
        {
            // Búsqueda por la Llave Primaria Compuesta
            return await _context.DetallePedido
                .FirstOrDefaultAsync(d => d.Clavepedido == clavePedido &&
                                         d.Claveproducto == claveProducto);
        }

        public async Task<DetallePedidoEntity> CreateAsync(DetallePedidoCreateDTO detalle)
        {
            // Ejecución del Procedimiento Almacenado con Comillas y Validaciones
            // Si el procedimiento lanza RAISE EXCEPTION, EF Core disparará una excepción aquí.
            await _context.Database.ExecuteSqlInterpolatedAsync($@"
                CALL validar_detalle_pedido(
                    {detalle.ClavePedido}, 
                    {detalle.Claveproducto}, 
                    {detalle.cantidad}, 
                    {detalle.descripcion}, 
                    {detalle.tipo_detalle}
                )");

            // Una vez insertado exitosamente, recuperamos la entidad para confirmación
            var resultado = await GetByIdAsync(detalle.ClavePedido, detalle.Claveproducto);
            return resultado!;
        }

        public async Task UpdateAsync(string clavePedido, string claveProducto, DetallePedidoDTO detalle)
        {
            var entity = await GetByIdAsync(clavePedido, claveProducto);

            if (entity != null)
            {
                // Actualizamos los campos respetando las minúsculas del modelo Entity
                entity.cantidad = detalle.cantidad;
                entity.descripcion = detalle.descripcion;
                entity.tipo_detalle = detalle.tipo_detalle;

                _context.DetallePedido.Update(entity);
                await _context.SaveChangesAsync();
            }
        }

        public async Task DeleteAsync(string clavePedido, string claveProducto)
        {
            var entity = await GetByIdAsync(clavePedido, claveProducto);

            if (entity != null)
            {
                _context.DetallePedido.Remove(entity);
                await _context.SaveChangesAsync();
            }
        }
    }
}