using Microsoft.EntityFrameworkCore;
using WebApplication1.Database.Interfaces;
using WebApplication1.Models.Persistence;
using WebApplication1.Repositories.Interfaces;

namespace WebApplication1.Repositories;

public class CellsRepository: ICellsRepository
{
    private readonly IDatabase _database;
    public CellsRepository(IDatabase database)
    {
        _database = database;
    }

    public async Task<List<Cell>> GetAllAvailableCells()
    {
        return await _database.CeldasParqueo
            .Where(c => !c.Ocupado)
            .ToListAsync();
    }

    public async Task<List<Cell>> GetAvailableCellsForLengthAndWidth(decimal length, decimal width)
    {
        return await _database.CeldasParqueo
            .Where(c =>  !c.Ocupado && c.Largo >= length && c.Ancho >= width)
            .ToListAsync();
    }

    public async Task<Cell> GetNextAvailableCell()
    {
        return await _database.CeldasParqueo.FindAsync(1); // Placeholder logic
    }

    public async Task<bool> OccupyCellAsync(string cellId)
    {
        var cell = await _database.CeldasParqueo.FindAsync(cellId);
        if (cell == null) return false;
        if (!cell.Ocupado)
        {
            cell.Ocupado = true;
            await _database.SaveAsync();
            return true;
        }
        return false;
    }

    public async Task<Cell?> GetCellByIdAsync(string cellId)
    {
        return await _database.CeldasParqueo.FindAsync(cellId);
    }
}
