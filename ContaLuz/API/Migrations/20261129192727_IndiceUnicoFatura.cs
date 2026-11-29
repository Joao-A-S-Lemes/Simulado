using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace API.Migrations
{
    /// <inheritdoc />
    public partial class IndiceUnicoFatura : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Faturas_ConsumidorId",
                table: "Faturas");

            migrationBuilder.CreateIndex(
                name: "IX_Faturas_ConsumidorId_Mes_Ano",
                table: "Faturas",
                columns: new[] { "ConsumidorId", "Mes", "Ano" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Faturas_ConsumidorId_Mes_Ano",
                table: "Faturas");

            migrationBuilder.CreateIndex(
                name: "IX_Faturas_ConsumidorId",
                table: "Faturas",
                column: "ConsumidorId");
        }
    }
}
