namespace WebApplication1.Models.Persistence;

public class Cell
{
    public int CeldaId { get; set; }
    public string NumeroCelda { get; set; }
    public int Piso { get; set; }
    public decimal Ancho { get; set; }
    public decimal Largo { get; set; }
    public bool Ocupado { get; set; }
    public DateTime FechaUltimaActualizacion { get; set; }
}
