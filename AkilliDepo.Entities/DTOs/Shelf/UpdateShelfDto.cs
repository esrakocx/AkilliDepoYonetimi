namespace AkilliDepo.Entities.DTOs.Shelf
{
    public class UpdateShelfDto
    {
        public int Id { get; set; }
        public string CompanyId { get; set; } = string.Empty;
        public string Code { get; set; } = string.Empty;
        public string Section { get; set; } = string.Empty;
        public int Capacity { get; set; }
        public int WarehouseId { get; set; }
    }
}
