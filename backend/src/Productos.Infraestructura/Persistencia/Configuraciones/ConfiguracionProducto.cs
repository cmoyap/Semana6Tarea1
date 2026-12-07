using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Productos.Dominio.Entidades;

namespace Productos.Infraestructura.Persistencia.Configuraciones;

public class ConfiguracionProducto : IEntityTypeConfiguration<Producto>
{
    public void Configure(EntityTypeBuilder<Producto> configurador)
    {
        configurador.ToTable("productos");
        configurador.HasKey(producto => producto.Id);

        configurador.Property(producto => producto.Id)
            .HasColumnName("id")
            .UseIdentityByDefaultColumn();

        configurador.Property(producto => producto.Codigo)
            .HasColumnName("codigo")
            .HasMaxLength(30)
            .IsRequired();

        configurador.Property(producto => producto.Nombre)
            .HasColumnName("nombre")
            .HasMaxLength(100)
            .IsRequired();

        configurador.Property(producto => producto.Descripcion)
            .HasColumnName("descripcion")
            .HasMaxLength(500);

        configurador.Property(producto => producto.Precio)
            .HasColumnName("precio")
            .HasPrecision(12, 2);

        configurador.Property(producto => producto.Stock)
            .HasColumnName("stock");

        configurador.Property(producto => producto.Categoria)
            .HasColumnName("categoria")
            .HasMaxLength(50)
            .IsRequired();

        configurador.Property(producto => producto.Activo)
            .HasColumnName("activo")
            .HasDefaultValue(true);

        configurador.Property(producto => producto.FechaCreacion)
            .HasColumnName("fecha_creacion")
            .HasDefaultValueSql("now()");

        configurador.Property(producto => producto.FechaActualizacion)
            .HasColumnName("fecha_actualizacion");

        configurador.HasIndex(producto => producto.Codigo)
            .IsUnique()
            .HasDatabaseName("ux_productos_codigo");
    }
}
