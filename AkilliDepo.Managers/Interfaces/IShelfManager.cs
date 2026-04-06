using AkilliDepo.Entities.DTOs.Shelf;
using AkilliDepo.Entities.Models;

namespace AkilliDepo.Managers.Interfaces
{
    public interface IShelfManager
    {
        Task<List<Shelf>> GetByWarehouseAsync(int warehouseId, string companyId);
        Task<List<Shelf>> GetAllByCompanyAsync(string companyId);
        Task<Shelf> CreateAsync(CreateShelfDto dto);
        Task<Shelf> UpdateAsync(UpdateShelfDto dto);
        Task SoftDeleteAsync(int id, string companyId);
    }
}
