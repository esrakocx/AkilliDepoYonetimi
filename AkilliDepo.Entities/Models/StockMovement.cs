using AkilliDepo.Entities.Models.Enums;

namespace AkilliDepo.Entities.Models
{
    public class StockMovement : BaseEntity
    {
        public int ProductId { get; set; }
        public MovementType MovementType { get; set; }
        public int Quantity { get; set; }
        public string? ReferenceNo { get; set; }
        public string? Description { get; set; }
        public DateTime MovementDate { get; set; } = DateTime.UtcNow;

        public Product Product { get; set; } = null!;
    }
}
