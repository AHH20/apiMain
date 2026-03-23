using AbarrotesRS.BasedeDatos.Models;
using AbarrotesRS.DTO;

namespace AbarrotesRS.Services.Interface
{
    public interface IUnidadVentaService
    {
        // GET → Obtener lista completa de unidades de venta
        Task<IEnumerable<UnidadVentaEntity>> ListarUnidadesVentaAsync();

        // GET → Obtener una por su clave (ej: UV001)
        Task<UnidadVentaEntity?> ObtenerPorIdAsync(string claveUnidadVenta);

        // POST → Registra usando el DTO y retorna la entidad con su nueva PK
        Task<UnidadVentaEntity> RegistrarUnidadVentaAsync(UnidadVentaDTO unidadVentaDto);

        // PUT → Actualización de datos
        Task ActualizarUnidadVentaAsync(string claveUnidadVenta, UnidadVentaDTO unidadVentaDto);

        // DELETE → Eliminación (o borrado lógico)
        Task EliminarUnidadVentaAsync(string claveUnidadVenta);
    }
}