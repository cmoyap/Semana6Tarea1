using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;
using Productos.Infraestructura.Persistencia;

#nullable disable

namespace Productos.Infraestructura.Persistencia.Migraciones;

[DbContext(typeof(ContextoProductos))]
[Migration("20261207105703_CreacionInicialProductos")]
partial class _20261207105703_CreacionInicialProductos
{
    protected override void BuildTargetModel(ModelBuilder modelBuilder)
    {
#pragma warning disable 612, 618
        modelBuilder
            .HasAnnotation("ProductVersion", "11.0.0")
            .HasAnnotation("Relational:MaxIdentifierLength", 63);

        NpgsqlModelBuilderExtensions.UseIdentityByDefaultColumns(modelBuilder);

        modelBuilder.Entity("Productos.Dominio.Entidades.Producto", b =>
            {
                var id = b.Property<int>("Id")
                    .ValueGeneratedOnAdd()
                    .HasColumnType("integer")
                    .HasColumnName("id");

                NpgsqlPropertyBuilderExtensions.UseIdentityByDefaultColumn(id);

                b.Property<bool>("Activo")
                    .ValueGeneratedOnAdd()
                    .HasColumnType("boolean")
                    .HasDefaultValue(true)
                    .HasColumnName("activo");

                b.Property<string>("Categoria")
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnType("character varying(50)")
                    .HasColumnName("categoria");

                b.Property<string>("Codigo")
                    .IsRequired()
                    .HasMaxLength(30)
                    .HasColumnType("character varying(30)")
                    .HasColumnName("codigo");

                b.Property<string>("Descripcion")
                    .IsRequired()
                    .HasMaxLength(500)
                    .HasColumnType("character varying(500)")
                    .HasColumnName("descripcion");

                b.Property<DateTime?>("FechaActualizacion")
                    .HasColumnType("timestamp with time zone")
                    .HasColumnName("fecha_actualizacion");

                b.Property<DateTime>("FechaCreacion")
                    .ValueGeneratedOnAdd()
                    .HasColumnType("timestamp with time zone")
                    .HasColumnName("fecha_creacion")
                    .HasDefaultValueSql("now()");

                b.Property<string>("Nombre")
                    .IsRequired()
                    .HasMaxLength(100)
                    .HasColumnType("character varying(100)")
                    .HasColumnName("nombre");

                b.Property<decimal>("Precio")
                    .HasPrecision(12, 2)
                    .HasColumnType("numeric(12,2)")
                    .HasColumnName("precio");

                b.Property<int>("Stock")
                    .HasColumnType("integer")
                    .HasColumnName("stock");

                b.HasKey("Id");

                b.HasIndex("Codigo")
                    .IsUnique()
                    .HasDatabaseName("ux_productos_codigo");

                b.ToTable("productos");
            });
#pragma warning restore 612, 618
    }
}
