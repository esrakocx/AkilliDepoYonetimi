using AkilliDepo.Entities.Context;
using AkilliDepo.Entities.Models;
using AkilliDepo.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace AkilliDepo.Repositories.Implementations
{
    public class WarehouseRepository : GenericRepository<Warehouse>, IWarehouseRepository
    {
        public WarehouseRepository(AkilliDepoDbContext context) : base(context) { }

        public async Task<int> GetActiveCountAsync(string companyId)
        {
            return await _dbSet.CountAsync(w => w.CompanyId == companyId && !w.IsDeleted && w.IsActive);
        }
    }
}
