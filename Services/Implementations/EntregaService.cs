using AbarrotesRS.DTO;
using AbarrotesRS.Interfaces;
using AbarrotesRS.Models;
using AbarrotesRS.Services.Interface;

namespace AbarrotesRS.Services.Implementations
{
    public class EntregaService : IEntregaService
    {
        private readonly IEntregaRepository _entregaRepository;

        public EntregaService(IEntregaRepository entregaRepository)
        {
            _entregaRepository = entregaRepository;
        }

        // 1. GET ALL (Retorna lista de Entidades)
        public async Task<IEnumerable<EntregaEntity>> GetAllEntregasAsync()
        {
            return await _entregaRepository.GetAllAsync();
        }

        // 2. GET BY ID (Retorna la Entidad completa)
        public async Task<EntregaEntity?> GetEntregaByClaveAsync(string claveEntrega)
        {
            if (string.IsNullOrWhiteSpace(claveEntrega)) return null;
            return await _entregaRepository.GetByClaveAsync(claveEntrega);
        }

        // 3. CREATE (Recibe DTO, retorna Entidad con clave generada)
        public async Task<EntregaEntity> CreateEntregaAsync(EntregaDTO entregaDto)
        {
            // Validaciones básicas de nulidad y campos vacíos
            if (entregaDto == null)
                throw new ArgumentException("Los datos de la entrega son obligatorios.");

            if (string.IsNullOrWhiteSpace(entregaDto.clavePedido))
                throw new ArgumentException("Debe proporcionar la clave del pedido.");

            if (entregaDto.total <= 0)
                throw new ArgumentException("El total debe ser mayor a 0.");

            if (string.IsNullOrWhiteSpace(entregaDto.tipo_entrega))
                throw new ArgumentException("El tipo de entrega no puede estar vacío.");

            // Mapeo a Entidad para el Repositorio
            var entidad = new EntregaEntity
            {
                total = entregaDto.total,
                descripcion = entregaDto.descripcion ?? string.Empty,
                tipo_entrega = entregaDto.tipo_entrega,
                clavePedido = entregaDto.clavePedido
            };

            // El Repo invoca el PROCEDURE y retorna la entidad con ID y Fecha
            return await _entregaRepository.CreateAsync(entidad);
        }

        // 4. UPDATE
        public async Task<bool> UpdateEntregaAsync(string claveEntrega, EntregaDTO entregaDto)
        {
            if (string.IsNullOrWhiteSpace(claveEntrega)) return false;

            var existente = await _entregaRepository.GetByClaveAsync(claveEntrega);
            if (existente == null) return false;

            // Actualización de campos permitidos
            existente.descripcion = entregaDto.descripcion ?? existente.descripcion;
            existente.estado = entregaDto.estado ?? existente.estado;

            if (entregaDto.total > 0)
                existente.total = entregaDto.total;

            return await _entregaRepository.UpdateAsync(existente);
        }

        // 5. DELETE
        public async Task<bool> DeleteEntregaAsync(string claveEntrega)
        {
            if (string.IsNullOrWhiteSpace(claveEntrega)) return false;
            return await _entregaRepository.DeleteAsync(claveEntrega);
        }
    }
}