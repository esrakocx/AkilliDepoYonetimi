using AkilliDepo.Entities.Models;
using Microsoft.EntityFrameworkCore;

namespace AkilliDepo.Entities.Context
{
    public class AkilliDepoDbContext : DbContext
    {
        public AkilliDepoDbContext(DbContextOptions<AkilliDepoDbContext> options)
            : base(options) { }

        public DbSet<Warehouse> Warehouses { get; set; }
        public DbSet<Shelf> Shelves { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<StockMovement> StockMovements { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Warehouse>().HasQueryFilter(x => !x.IsDeleted);
            modelBuilder.Entity<Shelf>().HasQueryFilter(x => !x.IsDeleted);
            modelBuilder.Entity<Product>().HasQueryFilter(x => !x.IsDeleted);
            modelBuilder.Entity<StockMovement>().HasQueryFilter(x => !x.IsDeleted);

            modelBuilder.Entity<Warehouse>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Name).IsRequired().HasMaxLength(200);
                entity.Property(e => e.Location).IsRequired().HasMaxLength(300);
                entity.Property(e => e.CompanyId).IsRequired().HasMaxLength(50);
                entity.HasIndex(e => e.CompanyId);
            });

            modelBuilder.Entity<Shelf>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Code).IsRequired().HasMaxLength(20);
                entity.Property(e => e.Section).IsRequired().HasMaxLength(10);
                entity.Property(e => e.CompanyId).IsRequired().HasMaxLength(50);
                entity.HasIndex(e => e.CompanyId);
                entity.HasOne(e => e.Warehouse)
                      .WithMany(w => w.Shelves)
                      .HasForeignKey(e => e.WarehouseId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<Product>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Name).IsRequired().HasMaxLength(300);
                entity.Property(e => e.SKU).IsRequired().HasMaxLength(50);
                entity.Property(e => e.Category).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Unit).IsRequired().HasMaxLength(20);
                entity.Property(e => e.UnitPrice).HasColumnType("decimal(18,2)");
                entity.Property(e => e.CompanyId).IsRequired().HasMaxLength(50);
                entity.HasIndex(e => e.CompanyId);
                entity.HasIndex(e => e.SKU);
                entity.HasOne(e => e.Shelf)
                      .WithMany(s => s.Products)
                      .HasForeignKey(e => e.ShelfId)
                      .OnDelete(DeleteBehavior.SetNull);
            });

            modelBuilder.Entity<StockMovement>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.CompanyId).IsRequired().HasMaxLength(50);
                entity.HasIndex(e => e.CompanyId);
                entity.HasOne(e => e.Product)
                      .WithMany(p => p.StockMovements)
                      .HasForeignKey(e => e.ProductId)
                      .OnDelete(DeleteBehavior.Restrict);
            });
        }
    }
}
