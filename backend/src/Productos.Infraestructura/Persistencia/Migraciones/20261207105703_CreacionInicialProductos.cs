using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Productos.Infraestructura.Persistencia.Migraciones;

public partial class _20261207105703_CreacionInicialProductos : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "productos",
            columns: table => new
            {
                id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                codigo = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                nombre = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                descripcion = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                precio = table.Column<decimal>(type: "numeric(12,2)", precision: 12, scale: 2, nullable: false),
                stock = table.Column<int>(type: "integer", nullable: false),
                categoria = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                activo = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                fecha_creacion = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()"),
                fecha_actualizacion = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_productos", x => x.id);
            });

        migrationBuilder.CreateIndex(
            name: "ux_productos_codigo",
            table: "productos",
            column: "codigo",
            unique: true);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "productos");
    }
}
