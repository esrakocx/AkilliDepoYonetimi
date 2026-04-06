using AkilliDepo.Entities.Models.Enums;

namespace AkilliDepo.Entities.DTOs.StockMovement
{
    public class CreateStockMovementDto
    {
        public string CompanyId { get; set; } = string.Empty;
        public int ProductId { get; set; }
        public MovementType MovementType { get; set; }
        public int Quantity { get; set; }
        public string? ReferenceNo { get; set; }
        public string? Description { get; set; }
    }
}
