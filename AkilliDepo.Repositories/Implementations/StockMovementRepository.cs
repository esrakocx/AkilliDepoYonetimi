using AkilliDepo.Entities.Context;
using AkilliDepo.Entities.DTOs;
using AkilliDepo.Entities.DTOs.StockMovement;
using AkilliDepo.Entities.Models;
using AkilliDepo.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace AkilliDepo.Repositories.Implementations
{
    public class StockMovementRepository : GenericRepository<StockMovement>, IStockMovementRepository
    {
        public StockMovementRepository(AkilliDepoDbContext context) : base(context) { }

        public async Task<PaginatedResponse<StockMovementListDto>> GetPaginatedAsync(PaginatedRequest request)
        {
            var query = _context.StockMovements
                .Include(sm => sm.Product)
                .Where(sm => sm.CompanyId == request.CompanyId && !sm.IsDeleted);

            if (!string.IsNullOrWhiteSpace(request.Search))
            {
                var search = request.Search.ToLower();
                query = query.Where(sm =>
                    sm.Product.Name.ToLower().Contains(search) ||
                    sm.Product.SKU.ToLower().Contains(search) ||
                    (sm.ReferenceNo != null && sm.ReferenceNo.ToLower().Contains(search))
                );
            }

            var totalCount = await query.CountAsync();

            var data = await query
                .OrderByDescending(sm => sm.MovementDate)
                .Skip((request.Page - 1) * request.PageSize)
                .Take(request.PageSize)
                .Select(sm => new StockMovementListDto
                {
                    Id = sm.Id,
                    ProductName = sm.Product.Name,
                    ProductSKU = sm.Product.SKU,
                    MovementType = sm.MovementType,
                    Quantity = sm.Quantity,
                    ReferenceNo = sm.ReferenceNo,
                    Description = sm.Description,
                    MovementDate = sm.MovementDate
                })
                .ToListAsync();

            return new PaginatedResponse<StockMovementListDto>
            {
                Success = true,
                Data = data,
                TotalCount = totalCount,
                Page = request.Page,
                PageSize = request.PageSize,
                TotalPages = (int)Math.Ceiling((double)totalCount / request.PageSize)
            };
        }

        public async Task<int> GetTodayMovementCountAsync(string companyId)
        {
            var today = DateTime.UtcNow.Date;
            return await _dbSet.CountAsync(sm => sm.CompanyId == companyId && !sm.IsDeleted && sm.MovementDate.Date == today);
        }
    }
}
