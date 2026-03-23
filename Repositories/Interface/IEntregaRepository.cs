using AbarrotesRS.Models;



namespace AbarrotesRS.Interfaces
{
    public interface IEntregaRepository
    {
        // GET (Todos)
        Task<IEnumerable<EntregaEntity>> GetAllAsync();

        // GET por ID (ClaveEntrega)
        Task<EntregaEntity?> GetByClaveAsync(string claveEntrega);

        // CREATE
        Task<EntregaEntity> CreateAsync(EntregaEntity entrega);

        // UPDATE
        Task<bool> UpdateAsync(EntregaEntity entrega);

        // DELETE
        Task<bool> DeleteAsync(string claveEntrega);
    }
}