using AbarrotesRS.BasedeDatos.Models;
using AbarrotesRS.DTO;

namespace AbarrotesRS.Services.Interface
{
    public interface IUnidadMedidaService
    {
        // GET → Obtener lista completa
        Task<IEnumerable<UnidadMedidaEntity>> ListarUnidadesAsync();

        // GET → Obtener una por su clave
        Task<UnidadMedidaEntity?> ObtenerPorIdAsync(string claveUnidad);

        // POST → Recibe DTO y devuelve la entidad creada (para obtener la clave generada)
        Task<UnidadMedidaEntity> RegistrarUnidadAsync(UnidadMedidaDTO unidadMedidaDto);

        // PUT → Recibe clave y DTO, devuelve Task (void asíncrono)
        Task ActualizarUnidadAsync(string claveUnidad, UnidadMedidaDTO unidadMedidaDto);

        // DELETE → Recibe clave, devuelve Task (void asíncrono)
        Task EliminarUnidadAsync(string claveUnidad);
    }
}