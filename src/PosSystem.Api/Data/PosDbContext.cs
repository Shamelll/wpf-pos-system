using Microsoft.EntityFrameworkCore;
using PosSystem.Api.Entities;

namespace PosSystem.Api.Data
{
    public class PosDbContext(DbContextOptions<PosDbContext> options) : DbContext(options)
    {
        public DbSet<CategoryEntity> Categories => Set<CategoryEntity>();
        public DbSet<ProductEntity> Products => Set<ProductEntity>();
        public DbSet<SaleEntity> Sales => Set<SaleEntity>();
        public DbSet<SaleItemEntity> SaleItems => Set<SaleItemEntity>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // A sale has many items, and each item points back to its sale through SaleId.
            // Without this, EF can't tell that SaleId is the foreign key (there's no Sale
            // navigation on SaleItemEntity) and would create its own hidden SaleEntityId column.
            modelBuilder.Entity<SaleEntity>()
                .HasMany(s => s.Items)
                .WithOne()
                .HasForeignKey(i => i.SaleId);
        }
    }
}
