using AbarrotesRS.DTO;
using AbarrotesRS.Models;

namespace AbarrotesRS.Services.Interface
{
    public interface IEntregaService
    {// 1. GET ALL: Retorna la lista de entidades directamente
        Task<IEnumerable<EntregaEntity>> GetAllEntregasAsync();

        // 2. GET BY ID: Retorna la entidad (incluye la claveEntrega)
        Task<EntregaEntity?> GetEntregaByClaveAsync(string claveEntrega);

        // 3. CREATE: Recibe los datos del DTO pero retorna la Entidad creada por la DB
        Task<EntregaEntity> CreateEntregaAsync(EntregaDTO entregaDto);

        // 4. UPDATE: Recibe la clave y el DTO con los cambios
        Task<bool> UpdateEntregaAsync(string claveEntrega, EntregaDTO entregaDto);

        // 5. DELETE: Borrado básico por clave
        Task<bool> DeleteEntregaAsync(string claveEntrega);
    }
}