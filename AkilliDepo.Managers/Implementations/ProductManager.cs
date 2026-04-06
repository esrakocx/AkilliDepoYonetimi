using AkilliDepo.Entities.DTOs;
using AkilliDepo.Entities.DTOs.Product;
using AkilliDepo.Entities.Models;
using AkilliDepo.Managers.Interfaces;
using AkilliDepo.Repositories.Interfaces;

namespace AkilliDepo.Managers.Implementations
{
    public class ProductManager : IProductManager
    {
        private readonly IProductRepository _productRepository;
        private readonly IWarehouseRepository _warehouseRepository;
        private readonly IStockMovementRepository _stockMovementRepository;

        public ProductManager(
            IProductRepository productRepository,
            IWarehouseRepository warehouseRepository,
            IStockMovementRepository stockMovementRepository)
        {
            _productRepository = productRepository;
            _warehouseRepository = warehouseRepository;
            _stockMovementRepository = stockMovementRepository;
        }

        public async Task<Product?> GetByIdAsync(int id, string companyId)
        {
            return await _productRepository.GetByIdAsync(id, companyId);
        }

        public async Task<PaginatedResponse<ProductListDto>> GetPaginatedAsync(PaginatedRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.CompanyId))
                throw new ArgumentException("CompanyId zorunludur.");

            if (request.Page < 1) request.Page = 1;
            if (request.PageSize < 1) request.PageSize = 25;

            return await _productRepository.GetPaginatedAsync(request);
        }

        public async Task<Product> CreateAsync(CreateProductDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.CompanyId))
                throw new ArgumentException("CompanyId zorunludur.");
            if (string.IsNullOrWhiteSpace(dto.Name))
                throw new ArgumentException("Urun adi zorunludur.");
            if (string.IsNullOrWhiteSpace(dto.SKU))
                throw new ArgumentException("Stok kodu (SKU) zorunludur.");
            if (dto.UnitPrice < 0)
                throw new ArgumentException("Birim fiyat negatif olamaz.");

            var existing = await _productRepository.GetBySkuAsync(dto.SKU, dto.CompanyId);
            if (existing != null)
                throw new InvalidOperationException("Bu stok kodu zaten kullanilmaktadir.");

            var product = new Product
            {
                CompanyId = dto.CompanyId,
                Name = dto.Name,
                SKU = dto.SKU,
                Category = dto.Category,
                Brand = dto.Brand,
                Description = dto.Description,
                UnitPrice = dto.UnitPrice,
                Unit = dto.Unit,
                MinimumStock = dto.MinimumStock,
                ShelfId = dto.ShelfId,
                CurrentStock = 0
            };

            return await _productRepository.CreateAsync(product);
        }

        public async Task<Product> UpdateAsync(UpdateProductDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.CompanyId))
                throw new ArgumentException("CompanyId zorunludur.");

            var existing = await _productRepository.GetByIdAsync(dto.Id, dto.CompanyId);
            if (existing == null)
                throw new KeyNotFoundException("Urun bulunamadi.");
            if (existing.CompanyId != dto.CompanyId)
                throw new UnauthorizedAccessException("Bu kaynaga erisim yetkiniz yok.");

            var skuCheck = await _productRepository.GetBySkuAsync(dto.SKU, dto.CompanyId);
            if (skuCheck != null && skuCheck.Id != dto.Id)
                throw new InvalidOperationException("Bu stok kodu baska bir urun tarafindan kullanilmaktadir.");

            existing.Name = dto.Name;
            existing.SKU = dto.SKU;
            existing.Category = dto.Category;
            existing.Brand = dto.Brand;
            existing.Description = dto.Description;
            existing.UnitPrice = dto.UnitPrice;
            existing.Unit = dto.Unit;
            existing.MinimumStock = dto.MinimumStock;
            existing.ShelfId = dto.ShelfId;

            await _productRepository.UpdateAsync(existing);
            return existing;
        }

        public async Task SoftDeleteAsync(int id, string companyId)
        {
            var existing = await _productRepository.GetByIdAsync(id, companyId);
            if (existing == null)
                throw new KeyNotFoundException("Urun bulunamadi.");
            if (existing.CompanyId != companyId)
                throw new UnauthorizedAccessException("Bu kaynaga erisim yetkiniz yok.");

            await _productRepository.SoftDeleteAsync(existing);
        }

        public async Task<object> GetDashboardStatsAsync(string companyId)
        {
            var totalProducts = await _productRepository.GetTotalCountAsync(companyId);
            var lowStockCount = await _productRepository.GetLowStockCountAsync(companyId);
            var totalValue = await _productRepository.GetTotalStockValueAsync(companyId);
            var activeWarehouses = await _warehouseRepository.GetActiveCountAsync(companyId);
            var todayMovements = await _stockMovementRepository.GetTodayMovementCountAsync(companyId);

            return new
            {
                TotalProducts = totalProducts,
                LowStockCount = lowStockCount,
                TotalStockValue = totalValue,
                ActiveWarehouses = activeWarehouses,
                TodayMovements = todayMovements
            };
        }
    }
}
