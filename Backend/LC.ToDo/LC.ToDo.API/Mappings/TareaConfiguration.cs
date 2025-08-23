using LC.ToDo.Dominio.Entidades;
using LC.ToDo.Dominio.EstatusYTipos;
using LC.ToDo.Dominio.Helpers;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LC.ToDo.API.Mappings
{
    internal class TareaConfiguration : IEntityTypeConfiguration<Tarea>
    {
        public void Configure(EntityTypeBuilder<Tarea> builder)
        {
            builder.ToTable("tareas")
                .HasKey(x => x.TareaId);

            builder.Property(x => x.Titulo)
                .HasColumnType("nvarchar")
                .HasMaxLength(70)
                .IsRequired();

            builder.Property(x => x.Descripcion)
                .HasColumnType("nvarchar")
                .HasMaxLength(300)
                .IsRequired();

            builder.Property(x => x.Estatus)
                .HasColumnType("char")
                .HasMaxLength(1)
                .HasConversion(
                    x => EnumUtil.ConvertirChar(x),
                    x => EnumUtil.ConvertirEnum<EstatusTarea>(x))
                .IsRequired();

            builder.Property(x => x.FechaCreacion)
                .IsRequired();

            builder.Property(x => x.FechaActualizacion)
                .IsRequired();

            builder.Property(x => x.FechaLimite)
                .IsRequired();
        }
    }
}
