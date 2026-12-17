using Microsoft.EntityFrameworkCore;
using PosSystem.Api.Entities;

namespace PosSystem.Api.Data
{
    public class PosDbContext(DbContextOptions<PosDbContext> options) : DbContext(options)
    {
        public DbSet<CategoryEntity> Categories => Set<CategoryEntity>();
        // add one DbSet per table, the same way
    }
}
