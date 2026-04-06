namespace AkilliDepo.Entities.Models
{
    public class Shelf : BaseEntity
    {
        public string Code { get; set; } = string.Empty;
        public string Section { get; set; } = string.Empty;
        public int Capacity { get; set; }
        public int CurrentStock { get; set; } = 0;
        public int WarehouseId { get; set; }

        public Warehouse Warehouse { get; set; } = null!;
        public ICollection<Product> Products { get; set; } = new List<Product>();
    }
}
