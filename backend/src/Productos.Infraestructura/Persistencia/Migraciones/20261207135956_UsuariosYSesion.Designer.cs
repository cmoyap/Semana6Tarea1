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
[Migration("20261207135956_UsuariosYSesion")]
partial class _20261207135956_UsuariosYSesion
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

        modelBuilder.Entity("Productos.Dominio.Entidades.Usuario", b =>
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

                b.Property<string>("ContrasenaHash")
                    .IsRequired()
                    .HasMaxLength(200)
                    .HasColumnType("character varying(200)")
                    .HasColumnName("contrasena_hash");

                b.Property<string>("NombreCompleto")
                    .IsRequired()
                    .HasMaxLength(150)
                    .HasColumnType("character varying(150)")
                    .HasColumnName("nombre_completo");

                b.Property<string>("NombreUsuario")
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnType("character varying(50)")
                    .HasColumnName("nombre_usuario");

                b.Property<string>("Rol")
                    .IsRequired()
                    .HasMaxLength(30)
                    .HasColumnType("character varying(30)")
                    .HasColumnName("rol");

                b.Property<string>("SesionActualId")
                    .HasMaxLength(64)
                    .HasColumnType("character varying(64)")
                    .HasColumnName("sesion_actual_id");

                b.Property<DateTime?>("UltimoAcceso")
                    .HasColumnType("timestamp with time zone")
                    .HasColumnName("ultimo_acceso");

                b.HasKey("Id");

                b.HasIndex("NombreUsuario")
                    .IsUnique()
                    .HasDatabaseName("ux_usuarios_nombre_usuario");

                b.ToTable("usuarios");
            });
#pragma warning restore 612, 618
    }
}
