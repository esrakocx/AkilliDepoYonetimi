using AkilliDepo.Entities.DTOs.Warehouse;
using AkilliDepo.Entities.Models;
using AkilliDepo.Managers.Interfaces;
using AkilliDepo.Repositories.Interfaces;

namespace AkilliDepo.Managers.Implementations
{
    public class WarehouseManager : IWarehouseManager
    {
        private readonly IWarehouseRepository _warehouseRepository;

        public WarehouseManager(IWarehouseRepository warehouseRepository)
        {
            _warehouseRepository = warehouseRepository;
        }

        public async Task<List<Warehouse>> GetAllByCompanyAsync(string companyId)
        {
            return await _warehouseRepository.GetAllByCompanyAsync(companyId);
        }

        public async Task<Warehouse> CreateAsync(CreateWarehouseDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.CompanyId))
                throw new ArgumentException("CompanyId zorunludur.");

            var warehouse = new Warehouse
            {
                CompanyId = dto.CompanyId,
                Name = dto.Name,
                Location = dto.Location,
                Description = dto.Description
            };

            return await _warehouseRepository.CreateAsync(warehouse);
        }

        public async Task<Warehouse> UpdateAsync(UpdateWarehouseDto dto)
        {
            var existing = await _warehouseRepository.GetByIdAsync(dto.Id, dto.CompanyId);
            if (existing == null) throw new KeyNotFoundException("Depo bulunamadi.");
            if (existing.CompanyId != dto.CompanyId) throw new UnauthorizedAccessException();

            existing.Name = dto.Name;
            existing.Location = dto.Location;
            existing.Description = dto.Description;

            await _warehouseRepository.UpdateAsync(existing);
            return existing;
        }

        public async Task SoftDeleteAsync(int id, string companyId)
        {
            var existing = await _warehouseRepository.GetByIdAsync(id, companyId);
            if (existing == null) throw new KeyNotFoundException("Depo bulunamadi.");
            if (existing.CompanyId != companyId) throw new UnauthorizedAccessException();

            await _warehouseRepository.SoftDeleteAsync(existing);
        }
    }
}
