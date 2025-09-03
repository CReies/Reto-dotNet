using Microsoft.EntityFrameworkCore;
using WebApplication1.Database.Config;
using WebApplication1.Database.Interfaces;
using WebApplication1.Models.Persistence;

namespace WebApplication1.Database;

public class Database(DbContextOptions options) : DbContext(options), IDatabase
{
    public DbSet<Cell> CeldasParqueo { get; set; }

    public async Task<bool> SaveAsync()
    {
        return await SaveChangesAsync() > 0;
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        EntityConfiguration(modelBuilder);
    }

    private static void EntityConfiguration(ModelBuilder modelBuilder)
    {
        new CellConfig(modelBuilder.Entity<Cell>());
    }
}
