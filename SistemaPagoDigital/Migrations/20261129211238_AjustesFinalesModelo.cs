using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SistemaPagoDigital.Migrations
{
    /// <inheritdoc />
    public partial class AjustesFinalesModelo : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "FechaValidacion",
                table: "Pagos",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "Tipo",
                table: "Movimientos",
                type: "int",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(30)",
                oldMaxLength: 30);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "FechaValidacion",
                table: "Pagos");

            migrationBuilder.AlterColumn<string>(
                name: "Tipo",
                table: "Movimientos",
                type: "nvarchar(30)",
                maxLength: 30,
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");
        }
    }
}
