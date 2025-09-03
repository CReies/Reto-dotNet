using WebApplication1.Repositories.Interfaces;
using WebApplication1.Services.Interfaces;
using System.Threading.Tasks;
using WebApplication1.Models.Dtos;
using WebApplication1.Config;
using System.Text.Json;

namespace WebApplication1.Services
{
    public class OccupyCellService : IOccupyCellService
    {
        private readonly ICellsRepository _repository;
        private readonly RabbitMqProducer _producer;

        public OccupyCellService(ICellsRepository repository, RabbitMqProducer producer)
        {
            _repository = repository;
            _producer = producer;
        }

        public async Task<bool> OccupyCellAsync(string cellId)
        {
            var updated = await _repository.OccupyCellAsync(cellId);
            if (updated)
            {
                var cell = await _repository.GetCellByIdAsync(cellId);
                if (cell != null)
                {
                    var dto = CellMapper.ToDto(cell);
                    var message = JsonSerializer.Serialize(dto);
                    await _producer.SendMessageAsync(message);
                }
            }
            return updated;
        }
    }
}
