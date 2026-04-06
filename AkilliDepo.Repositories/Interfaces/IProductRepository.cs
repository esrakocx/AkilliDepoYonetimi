using AkilliDepo.Entities.DTOs;
using AkilliDepo.Entities.DTOs.Product;
using AkilliDepo.Entities.Models;

namespace AkilliDepo.Repositories.Interfaces
{
    public interface IProductRepository : IGenericRepository<Product>
    {
        Task<PaginatedResponse<ProductListDto>> GetPaginatedAsync(PaginatedRequest request);
        Task<Product?> GetBySkuAsync(string sku, string companyId);
        Task<int> GetTotalCountAsync(string companyId);
        Task<int> GetLowStockCountAsync(string companyId);
        Task<decimal> GetTotalStockValueAsync(string companyId);
    }
}
