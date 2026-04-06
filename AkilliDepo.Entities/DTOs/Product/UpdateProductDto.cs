namespace AkilliDepo.Entities.DTOs.Product
{
    public class UpdateProductDto
    {
        public int Id { get; set; }
        public string CompanyId { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string SKU { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public string? Brand { get; set; }
        public string? Description { get; set; }
        public decimal UnitPrice { get; set; }
        public string Unit { get; set; } = "Adet";
        public int MinimumStock { get; set; }
        public int? ShelfId { get; set; }
    }
}
