using AkilliDepo.Entities.Models.Enums;

namespace AkilliDepo.Entities.DTOs.StockMovement
{
    public class StockMovementListDto
    {
        public int Id { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public string ProductSKU { get; set; } = string.Empty;
        public MovementType MovementType { get; set; }
        public string MovementTypeText => MovementType == MovementType.In ? "Giris" : "Cikis";
        public int Quantity { get; set; }
        public string? ReferenceNo { get; set; }
        public string? Description { get; set; }
        public DateTime MovementDate { get; set; }
    }
}
