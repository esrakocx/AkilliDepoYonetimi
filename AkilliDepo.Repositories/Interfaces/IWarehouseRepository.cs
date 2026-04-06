using AkilliDepo.Entities.Models;

namespace AkilliDepo.Repositories.Interfaces
{
    public interface IWarehouseRepository : IGenericRepository<Warehouse>
    {
        Task<int> GetActiveCountAsync(string companyId);
    }
}
