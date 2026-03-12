using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IMC.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AvaliacoesFisicas",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nome = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    DataRegistro = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Peso = table.Column<double>(type: "float", nullable: false),
                    Altura = table.Column<double>(type: "float", nullable: false),
                    Torax = table.Column<double>(type: "float", nullable: true),
                    Cintura = table.Column<double>(type: "float", nullable: true),
                    Abdomen = table.Column<double>(type: "float", nullable: true),
                    Sexo = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Quadril = table.Column<double>(type: "float", nullable: false),
                    CoxaDireita = table.Column<double>(type: "float", nullable: true),
                    CoxaEsquerda = table.Column<double>(type: "float", nullable: true),
                    PanturrilhaDireita = table.Column<double>(type: "float", nullable: true),
                    PanturrilhaEsquerda = table.Column<double>(type: "float", nullable: true),
                    BracoDireito = table.Column<double>(type: "float", nullable: true),
                    BracoEsquerdo = table.Column<double>(type: "float", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AvaliacoesFisicas", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AvaliacoesFisicas");
        }
    }
}
