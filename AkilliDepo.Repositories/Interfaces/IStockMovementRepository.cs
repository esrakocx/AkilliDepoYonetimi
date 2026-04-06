using AkilliDepo.Entities.DTOs;
using AkilliDepo.Entities.DTOs.StockMovement;
using AkilliDepo.Entities.Models;

namespace AkilliDepo.Repositories.Interfaces
{
    public interface IStockMovementRepository : IGenericRepository<StockMovement>
    {
        Task<PaginatedResponse<StockMovementListDto>> GetPaginatedAsync(PaginatedRequest request);
        Task<int> GetTodayMovementCountAsync(string companyId);
    }
}
