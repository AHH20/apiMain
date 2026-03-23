using AbarrotesRS.DTO;
// using AbarrotesRS.DTOs;

namespace AbarrotesRS.Services.Interfaces
{
    public interface IDetalleEntregaService
    {
        // 1. Debe coincidir con el Select(e => new DetalleEntregaDTO...)
        Task<IEnumerable<DetalleEntregaCreateDTO>> GetDetallesByEntregaAsync(string claveEntrega);

        // 2. Debe recibir el DTO de creación para el SP
        Task CrearDetalleAsync(DetalleEntregaCreateDTO dto);

        // 3. Debe tener los 5 campos de la PK + el DTO de actualización (6 parámetros en total)
        Task ActualizarDetalleAsync(
            string cEntrega,
            string cProveedor,
            string cProducto,
            string tDetalle,
            bool isExtra,
            DetalleEntregaUpdateDTO dto);

        // 4. Debe tener los 5 campos de la PK para localizar y borrar
        Task EliminarDetalleAsync(
            string cEntrega,
            string cProveedor,
            string cProducto,
            string tDetalle,
            bool isExtra);
    }
}