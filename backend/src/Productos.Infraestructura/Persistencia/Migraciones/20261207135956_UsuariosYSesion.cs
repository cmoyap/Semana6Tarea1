using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Productos.Infraestructura.Persistencia.Migraciones;

public partial class _20261207135956_UsuariosYSesion : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "usuarios",
            columns: table => new
            {
                id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                nombre_usuario = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                nombre_completo = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                contrasena_hash = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                rol = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                activo = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                sesion_actual_id = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: true),
                ultimo_acceso = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_usuarios", x => x.id);
            });

        migrationBuilder.CreateIndex(
            name: "ux_usuarios_nombre_usuario",
            table: "usuarios",
            column: "nombre_usuario",
            unique: true);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "usuarios");
    }
}
