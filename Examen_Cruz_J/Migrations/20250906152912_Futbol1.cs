using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Examen_Cruz_J.Migrations
{
    /// <inheritdoc />
    public partial class Futbol1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Futbolista",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NOMBRE = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    ALIMENTACION = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    EDAD = table.Column<int>(type: "int", nullable: false),
                    CIUDADANIA = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    FECHA_REGISTRO = table.Column<DateTime>(type: "datetime2", nullable: false),
                    PESO = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    GENERO = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    lUGARDENACIMIENTO = table.Column<string>(name: "lUGAR DE NACIMIENTO", type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Liga = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    PartidosJugados = table.Column<int>(name: "Partidos Jugados", type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Futbolista", x => x.ID);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Futbolista");
        }
    }
}
