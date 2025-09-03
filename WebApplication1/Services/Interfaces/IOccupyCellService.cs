using System.Threading.Tasks;

namespace WebApplication1.Services.Interfaces
{
    public interface IOccupyCellService
    {
        Task<bool> OccupyCellAsync(int cellId);
    }
}
