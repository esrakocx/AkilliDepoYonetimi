using AkilliDepo.Entities.Models;

namespace AkilliDepo.Repositories.Interfaces
{
    public interface IShelfRepository : IGenericRepository<Shelf>
    {
        Task<List<Shelf>> GetByWarehouseAsync(int warehouseId, string companyId);
    }
}
