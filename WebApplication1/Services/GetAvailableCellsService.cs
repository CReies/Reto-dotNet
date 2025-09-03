using WebApplication1.Models.Persistence;
using WebApplication1.Repositories.Interfaces;
using WebApplication1.Services.Interfaces;

namespace WebApplication1.Services;

public class GetAvailableCellsService: IGetAvailableCellsService
{
    private readonly ICellsRepository _cellsRepository;

    public GetAvailableCellsService(ICellsRepository cellsRepository)
    {
        _cellsRepository = cellsRepository;
    }
    

    public async Task<List<Cell>> Exec(decimal length, decimal width)
    {
        return await _cellsRepository.GetAvailableCellsForLengthAndWidth(length, width);
    }

}
