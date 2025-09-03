using WebApplication1.Models.Persistence;

namespace WebApplication1.Services.Interfaces;

public interface IGetAvailableCellsService
{
    Task<List<Cell>> Exec(decimal length, decimal width);
}

