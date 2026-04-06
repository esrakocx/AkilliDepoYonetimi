using AkilliDepo.Entities.DTOs;
using AkilliDepo.Entities.DTOs.Product;
using AkilliDepo.Entities.Models;

namespace AkilliDepo.Managers.Interfaces
{
    public interface IProductManager
    {
        Task<Product?> GetByIdAsync(int id, string companyId);
        Task<PaginatedResponse<ProductListDto>> GetPaginatedAsync(PaginatedRequest request);
        Task<Product> CreateAsync(CreateProductDto dto);
        Task<Product> UpdateAsync(UpdateProductDto dto);
        Task SoftDeleteAsync(int id, string companyId);
        Task<object> GetDashboardStatsAsync(string companyId);
    }
}
