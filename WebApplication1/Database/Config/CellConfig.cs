using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WebApplication1.Models.Persistence;

namespace WebApplication1.Database.Config;

public class CellConfig
{
    public CellConfig(EntityTypeBuilder<Cell> entityBuilder)
    {
        entityBuilder.HasKey(c => c.CeldaId);
        entityBuilder.Property(c => c.NumeroCelda).IsRequired();
        entityBuilder.Property(c => c.Piso).IsRequired();
        entityBuilder.Property(c => c.Ancho).IsRequired().HasColumnType("decimal(18,2)");
        entityBuilder.Property(c => c.Largo).IsRequired().HasColumnType("decimal(18,2)");
        entityBuilder.Property(c => c.Ocupado).IsRequired();
    }
}
