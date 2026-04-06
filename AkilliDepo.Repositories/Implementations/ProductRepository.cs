using AkilliDepo.Entities.Context;
using AkilliDepo.Entities.DTOs;
using AkilliDepo.Entities.DTOs.Product;
using AkilliDepo.Entities.Models;
using AkilliDepo.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace AkilliDepo.Repositories.Implementations
{
    public class ProductRepository : GenericRepository<Product>, IProductRepository
    {
        public ProductRepository(AkilliDepoDbContext context) : base(context) { }

        public async Task<PaginatedResponse<ProductListDto>> GetPaginatedAsync(PaginatedRequest request)
        {
            var query = _context.Products
                .Include(p => p.Shelf)
                    .ThenInclude(s => s!.Warehouse)
                .Where(p => p.CompanyId == request.CompanyId && !p.IsDeleted);

            if (!string.IsNullOrWhiteSpace(request.Search))
            {
                var search = request.Search.ToLower();
                query = query.Where(p =>
                    p.Name.ToLower().Contains(search) ||
                    p.SKU.ToLower().Contains(search) ||
                    p.Category.ToLower().Contains(search) ||
                    (p.Brand != null && p.Brand.ToLower().Contains(search))
                );
            }

            if (!string.IsNullOrWhiteSpace(request.Category))
            {
                query = query.Where(p => p.Category == request.Category);
            }

            query = request.SortBy?.ToLower() switch
            {
                "name" => request.SortDescending ? query.OrderByDescending(p => p.Name) : query.OrderBy(p => p.Name),
                "sku" => request.SortDescending ? query.OrderByDescending(p => p.SKU) : query.OrderBy(p => p.SKU),
                "stock" => request.SortDescending ? query.OrderByDescending(p => p.CurrentStock) : query.OrderBy(p => p.CurrentStock),
                "price" => request.SortDescending ? query.OrderByDescending(p => p.UnitPrice) : query.OrderBy(p => p.UnitPrice),
                _ => query.OrderByDescending(p => p.CreatedAt)
            };

            var totalCount = await query.CountAsync();

            var data = await query
                .Skip((request.Page - 1) * request.PageSize)
                .Take(request.PageSize)
                .Select(p => new ProductListDto
                {
                    Id = p.Id,
                    Name = p.Name,
                    SKU = p.SKU,
                    Category = p.Category,
                    Brand = p.Brand,
                    UnitPrice = p.UnitPrice,
                    Unit = p.Unit,
                    CurrentStock = p.CurrentStock,
                    MinimumStock = p.MinimumStock,
                    ShelfCode = p.Shelf != null ? p.Shelf.Code : null,
                    WarehouseName = p.Shelf != null && p.Shelf.Warehouse != null ? p.Shelf.Warehouse.Name : null,
                    CreatedAt = p.CreatedAt
                })
                .ToListAsync();

            return new PaginatedResponse<ProductListDto>
            {
                Success = true,
                Data = data,
                TotalCount = totalCount,
                Page = request.Page,
                PageSize = request.PageSize,
                TotalPages = (int)Math.Ceiling((double)totalCount / request.PageSize)
            };
        }

        public async Task<Product?> GetBySkuAsync(string sku, string companyId)
        {
            return await _dbSet.FirstOrDefaultAsync(p => p.SKU == sku && p.CompanyId == companyId && !p.IsDeleted);
        }

        public async Task<int> GetTotalCountAsync(string companyId)
        {
            return await _dbSet.CountAsync(p => p.CompanyId == companyId && !p.IsDeleted);
        }

        public async Task<int> GetLowStockCountAsync(string companyId)
        {
            return await _dbSet.CountAsync(p => p.CompanyId == companyId && !p.IsDeleted && p.CurrentStock <= p.MinimumStock);
        }

        public async Task<decimal> GetTotalStockValueAsync(string companyId)
        {
            return await _dbSet.Where(p => p.CompanyId == companyId && !p.IsDeleted).SumAsync(p => p.CurrentStock * p.UnitPrice);
        }
    }
}
