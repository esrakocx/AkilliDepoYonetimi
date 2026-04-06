using AkilliDepo.Entities.DTOs;
using AkilliDepo.Entities.DTOs.StockMovement;
using AkilliDepo.Entities.Models;
using AkilliDepo.Entities.Models.Enums;
using AkilliDepo.Managers.Interfaces;
using AkilliDepo.Repositories.Interfaces;

namespace AkilliDepo.Managers.Implementations
{
    public class StockMovementManager : IStockMovementManager
    {
        private readonly IStockMovementRepository _movementRepository;
        private readonly IProductRepository _productRepository;

        public StockMovementManager(
            IStockMovementRepository movementRepository,
            IProductRepository productRepository)
        {
            _movementRepository = movementRepository;
            _productRepository = productRepository;
        }

        public async Task<PaginatedResponse<StockMovementListDto>> GetPaginatedAsync(PaginatedRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.CompanyId))
                throw new ArgumentException("CompanyId zorunludur.");

            return await _movementRepository.GetPaginatedAsync(request);
        }

        public async Task<StockMovementListDto> CreateAsync(CreateStockMovementDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.CompanyId))
                throw new ArgumentException("CompanyId zorunludur.");
            if (dto.Quantity <= 0)
                throw new ArgumentException("Miktar sifirdan buyuk olmalidir.");

            var product = await _productRepository.GetByIdAsync(dto.ProductId, dto.CompanyId);
            if (product == null)
                throw new KeyNotFoundException("Urun bulunamadi.");
            if (product.CompanyId != dto.CompanyId)
                throw new UnauthorizedAccessException("Bu kaynaga erisim yetkiniz yok.");

            if (dto.MovementType == MovementType.Out && product.CurrentStock < dto.Quantity)
                throw new InvalidOperationException("Yetersiz stok. Mevcut: " + product.CurrentStock + ", Talep: " + dto.Quantity);

            if (dto.MovementType == MovementType.In)
                product.CurrentStock += dto.Quantity;
            else
                product.CurrentStock -= dto.Quantity;

            await _productRepository.UpdateAsync(product);

            var movement = new StockMovement
            {
                CompanyId = dto.CompanyId,
                ProductId = dto.ProductId,
                MovementType = dto.MovementType,
                Quantity = dto.Quantity,
                ReferenceNo = dto.ReferenceNo,
                Description = dto.Description,
                MovementDate = DateTime.UtcNow
            };

            await _movementRepository.CreateAsync(movement);

            return new StockMovementListDto
            {
                Id = movement.Id,
                ProductName = product.Name,
                ProductSKU = product.SKU,
                MovementType = movement.MovementType,
                Quantity = movement.Quantity,
                ReferenceNo = movement.ReferenceNo,
                Description = movement.Description,
                MovementDate = movement.MovementDate
            };
        }
    }
}
