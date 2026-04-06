namespace AkilliDepo.Entities.Models
{
    public class Warehouse : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty;
        public string? Description { get; set; }
        public bool IsActive { get; set; } = true;

        public ICollection<Shelf> Shelves { get; set; } = new List<Shelf>();
    }
}
