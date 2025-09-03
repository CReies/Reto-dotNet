using Microsoft.AspNetCore.Mvc;
using WebApplication1.Models.Dtos;
using WebApplication1.Models.Persistence;
using WebApplication1.Services.Interfaces;

namespace WebApplication1.Controllers
{
    [ApiController]
    [Route("api/celdas")]
    public class CellsController : ControllerBase
    {

        private readonly ILogger<CellsController> _logger;

        private readonly IGetAvailableCellsService _getAvailableCellsService;
        private readonly IOccupyCellService _occupyCellService;

        public CellsController(
            ILogger<CellsController> logger,
            IGetAvailableCellsService getAvailableCellsService,
            IOccupyCellService occupyCellService
        )
        {
            _logger = logger;
            _getAvailableCellsService = getAvailableCellsService;
            _occupyCellService = occupyCellService;
        }

        [HttpGet("disponibles")]
        public async Task<IActionResult> GetAvailableCells([FromQuery] decimal length, [FromQuery] decimal width)
        {
            try
            {
                var result = await _getAvailableCellsService.Exec(length, width);
                if (result == null)
                {
                    return NotFound("No available cells found.");
                }
                var dtos = result.Select(CellMapper.ToDto).ToList();
                return Ok(dtos);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while fetching available cells.");
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpPut("ocupar")]
        public async Task<IActionResult> OccupyCell()
        {
                var id = "1";
            try
            {
                var result = await _occupyCellService.OccupyCellAsync(id);
                if (result)
                    return Ok();
                return NotFound();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error occupying cell {id}");
                return StatusCode(500, "Internal server error");
            }
        }
    }
}
