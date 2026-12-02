using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SistemaPagoDigital.Migrations
{
    /// <inheritdoc />
    public partial class AjusteModelosFinancieros : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "CuentaId",
                table: "Pagos",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Pagos_CuentaId",
                table: "Pagos",
                column: "CuentaId");

            migrationBuilder.AddForeignKey(
                name: "FK_Pagos_Cuentas_CuentaId",
                table: "Pagos",
                column: "CuentaId",
                principalTable: "Cuentas",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Pagos_Cuentas_CuentaId",
                table: "Pagos");

            migrationBuilder.DropIndex(
                name: "IX_Pagos_CuentaId",
                table: "Pagos");

            migrationBuilder.DropColumn(
                name: "CuentaId",
                table: "Pagos");
        }
    }
}
