using AkilliDepo.Entities.DTOs.Warehouse;
using AkilliDepo.Entities.Models;

namespace AkilliDepo.Managers.Interfaces
{
    public interface IWarehouseManager
    {
        Task<List<Warehouse>> GetAllByCompanyAsync(string companyId);
        Task<Warehouse> CreateAsync(CreateWarehouseDto dto);
        Task<Warehouse> UpdateAsync(UpdateWarehouseDto dto);
        Task SoftDeleteAsync(int id, string companyId);
    }
}
