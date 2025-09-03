using Microsoft.EntityFrameworkCore;
using WebApplication1.Models.Persistence;

namespace WebApplication1.Database.Interfaces;

public interface IDatabase
{
    DbSet<Cell> CeldasParqueo { get; set; }
    Task<bool> SaveAsync();
}
