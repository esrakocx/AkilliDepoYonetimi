using AkilliDepo.Entities.DTOs;
using AkilliDepo.Entities.DTOs.StockMovement;

namespace AkilliDepo.Managers.Interfaces
{
    public interface IStockMovementManager
    {
        Task<PaginatedResponse<StockMovementListDto>> GetPaginatedAsync(PaginatedRequest request);
        Task<StockMovementListDto> CreateAsync(CreateStockMovementDto dto);
    }
}
