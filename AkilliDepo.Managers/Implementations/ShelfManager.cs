using AkilliDepo.Entities.DTOs.Shelf;
using AkilliDepo.Entities.Models;
using AkilliDepo.Managers.Interfaces;
using AkilliDepo.Repositories.Interfaces;

namespace AkilliDepo.Managers.Implementations
{
    public class ShelfManager : IShelfManager
    {
        private readonly IShelfRepository _shelfRepository;

        public ShelfManager(IShelfRepository shelfRepository)
        {
            _shelfRepository = shelfRepository;
        }

        public async Task<List<Shelf>> GetByWarehouseAsync(int warehouseId, string companyId)
        {
            return await _shelfRepository.GetByWarehouseAsync(warehouseId, companyId);
        }

        public async Task<List<Shelf>> GetAllByCompanyAsync(string companyId)
        {
            return await _shelfRepository.GetAllByCompanyAsync(companyId);
        }

        public async Task<Shelf> CreateAsync(CreateShelfDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.CompanyId))
                throw new ArgumentException("CompanyId zorunludur.");

            var shelf = new Shelf
            {
                CompanyId = dto.CompanyId,
                Code = dto.Code,
                Section = dto.Section,
                Capacity = dto.Capacity,
                WarehouseId = dto.WarehouseId
            };

            return await _shelfRepository.CreateAsync(shelf);
        }

        public async Task<Shelf> UpdateAsync(UpdateShelfDto dto)
        {
            var existing = await _shelfRepository.GetByIdAsync(dto.Id, dto.CompanyId);
            if (existing == null) throw new KeyNotFoundException("Raf bulunamadi.");
            if (existing.CompanyId != dto.CompanyId) throw new UnauthorizedAccessException();

            existing.Code = dto.Code;
            existing.Section = dto.Section;
            existing.Capacity = dto.Capacity;
            existing.WarehouseId = dto.WarehouseId;

            await _shelfRepository.UpdateAsync(existing);
            return existing;
        }

        public async Task SoftDeleteAsync(int id, string companyId)
        {
            var existing = await _shelfRepository.GetByIdAsync(id, companyId);
            if (existing == null) throw new KeyNotFoundException("Raf bulunamadi.");
            if (existing.CompanyId != companyId) throw new UnauthorizedAccessException();

            await _shelfRepository.SoftDeleteAsync(existing);
        }
    }
}
