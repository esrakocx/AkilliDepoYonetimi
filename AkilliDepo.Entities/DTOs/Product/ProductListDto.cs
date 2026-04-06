namespace AkilliDepo.Entities.DTOs.Product
{
    public class ProductListDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string SKU { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public string? Brand { get; set; }
        public decimal UnitPrice { get; set; }
        public string Unit { get; set; } = string.Empty;
        public int CurrentStock { get; set; }
        public int MinimumStock { get; set; }
        public string? ShelfCode { get; set; }
        public string? WarehouseName { get; set; }
        public bool IsLowStock => CurrentStock <= MinimumStock;
        public DateTime CreatedAt { get; set; }
    }
}
