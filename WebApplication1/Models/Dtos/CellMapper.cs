using WebApplication1.Models.Persistence;

namespace WebApplication1.Models.Dtos;

public static class CellMapper
{
    public static CellDto ToDto(Cell cell)
    {
        return new CellDto
        {
            NumeroCelda = cell.NumeroCelda,
            Piso = cell.Piso,
            Ancho = cell.Ancho,
            Largo = cell.Largo
        };
    }
}
