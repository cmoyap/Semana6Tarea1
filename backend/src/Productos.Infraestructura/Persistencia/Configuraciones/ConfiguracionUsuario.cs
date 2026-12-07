using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Productos.Dominio.Entidades;

namespace Productos.Infraestructura.Persistencia.Configuraciones;

public class ConfiguracionUsuario : IEntityTypeConfiguration<Usuario>
{
    public void Configure(EntityTypeBuilder<Usuario> configurador)
    {
        configurador.ToTable("usuarios");
        configurador.HasKey(usuario => usuario.Id);

        configurador.Property(usuario => usuario.Id)
            .HasColumnName("id")
            .UseIdentityByDefaultColumn();

        configurador.Property(usuario => usuario.NombreUsuario)
            .HasColumnName("nombre_usuario")
            .HasMaxLength(50)
            .IsRequired();

        configurador.Property(usuario => usuario.NombreCompleto)
            .HasColumnName("nombre_completo")
            .HasMaxLength(150)
            .IsRequired();

        configurador.Property(usuario => usuario.ContrasenaHash)
            .HasColumnName("contrasena_hash")
            .HasMaxLength(200)
            .IsRequired();

        configurador.Property(usuario => usuario.Rol)
            .HasColumnName("rol")
            .HasMaxLength(30)
            .IsRequired();

        configurador.Property(usuario => usuario.Activo)
            .HasColumnName("activo")
            .HasDefaultValue(true);

        configurador.Property(usuario => usuario.SesionActualId)
            .HasColumnName("sesion_actual_id")
            .HasMaxLength(64);

        configurador.Property(usuario => usuario.UltimoAcceso)
            .HasColumnName("ultimo_acceso");

        configurador.HasIndex(usuario => usuario.NombreUsuario)
            .IsUnique()
            .HasDatabaseName("ux_usuarios_nombre_usuario");
    }
}
