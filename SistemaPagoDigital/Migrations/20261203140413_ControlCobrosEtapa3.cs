using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SistemaPagoDigital.Migrations
{
    /// <inheritdoc />
    public partial class ControlCobrosEtapa3 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "FechaCancelacion",
                table: "Cobros",
                type: "datetime2",
                nullable: true);

            // El proyecto guarda las fechas en hora local. Esta actualización
            // presupone que la aplicación y SQL Server usan la misma hora local.
            migrationBuilder.Sql("""
                UPDATE [Cobros]
                SET [Estado] = N'Expirado'
                WHERE [Estado] = N'Pendiente' AND [FechaExpiracion] <= SYSDATETIME();

                IF EXISTS (
                    SELECT 1 FROM [Cobros]
                    WHERE [Estado] = N'Pendiente'
                    GROUP BY [CodigoVerificacion]
                    HAVING COUNT(*) > 1
                )
                    THROW 51000, N'Hay códigos pendientes repetidos. Esperá a que venzan y volvé a aplicar la migración.', 1;
                """);

            migrationBuilder.CreateIndex(
                name: "UX_Cobros_CodigoPendiente",
                table: "Cobros",
                column: "CodigoVerificacion",
                unique: true,
                filter: "[Estado] = 'Pendiente'");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "UX_Cobros_CodigoPendiente",
                table: "Cobros");

            migrationBuilder.DropColumn(
                name: "FechaCancelacion",
                table: "Cobros");
        }
    }
}
