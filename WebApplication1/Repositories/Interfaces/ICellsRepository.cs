using WebApplication1.Models.Persistence;

namespace WebApplication1.Repositories.Interfaces;

public interface ICellsRepository
{
    Task<List<Cell>> GetAllAvailableCells();
    Task<List<Cell>> GetAvailableCellsForLengthAndWidth(decimal length, decimal width);
    Task<Cell> GetNextAvailableCell();
    Task<bool> OccupyCellAsync(string cellId);
    Task<Cell?> GetCellByIdAsync(string cellId);
}
