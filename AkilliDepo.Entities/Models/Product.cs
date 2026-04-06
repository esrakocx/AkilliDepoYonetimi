namespace AkilliDepo.Entities.Models
{
    public class Product : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public string SKU { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public string? Brand { get; set; }
        public string? Description { get; set; }
        public decimal UnitPrice { get; set; }
        public string Unit { get; set; } = "Adet";
        public int CurrentStock { get; set; } = 0;
        public int MinimumStock { get; set; } = 0;
        public int? ShelfId { get; set; }

        public Shelf? Shelf { get; set; }
        public ICollection<StockMovement> StockMovements { get; set; } = new List<StockMovement>();
    }
}
