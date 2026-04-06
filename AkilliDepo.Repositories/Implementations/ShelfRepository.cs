using AkilliDepo.Entities.Context;
using AkilliDepo.Entities.Models;
using AkilliDepo.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace AkilliDepo.Repositories.Implementations
{
    public class ShelfRepository : GenericRepository<Shelf>, IShelfRepository
    {
        public ShelfRepository(AkilliDepoDbContext context) : base(context) { }

        public async Task<List<Shelf>> GetByWarehouseAsync(int warehouseId, string companyId)
        {
            return await _dbSet
                .Where(s => s.WarehouseId == warehouseId && s.CompanyId == companyId && !s.IsDeleted)
                .OrderBy(s => s.Code)
                .ToListAsync();
        }
    }
}
