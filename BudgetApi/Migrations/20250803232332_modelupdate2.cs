using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BudgetApi.Migrations
{
    /// <inheritdoc />
    public partial class modelupdate2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Budgets_Envelopes_DefaultEnvelopeId1",
                table: "Budgets");

            migrationBuilder.DropIndex(
                name: "IX_Budgets_DefaultEnvelopeId1",
                table: "Budgets");

            migrationBuilder.DropIndex(
                name: "IX_Budgets_TitheEnvelopeId",
                table: "Budgets");

            migrationBuilder.DropColumn(
                name: "DefaultEnvelopeId1",
                table: "Budgets");

            migrationBuilder.CreateIndex(
                name: "IX_Budgets_DefaultEnvelopeId",
                table: "Budgets",
                column: "DefaultEnvelopeId");

            migrationBuilder.CreateIndex(
                name: "IX_Budgets_TitheEnvelopeId",
                table: "Budgets",
                column: "TitheEnvelopeId");

            migrationBuilder.AddForeignKey(
                name: "FK_Budgets_Envelopes_DefaultEnvelopeId",
                table: "Budgets",
                column: "DefaultEnvelopeId",
                principalTable: "Envelopes",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Budgets_Envelopes_DefaultEnvelopeId",
                table: "Budgets");

            migrationBuilder.DropIndex(
                name: "IX_Budgets_DefaultEnvelopeId",
                table: "Budgets");

            migrationBuilder.DropIndex(
                name: "IX_Budgets_TitheEnvelopeId",
                table: "Budgets");

            migrationBuilder.AddColumn<int>(
                name: "DefaultEnvelopeId1",
                table: "Budgets",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Budgets_DefaultEnvelopeId1",
                table: "Budgets",
                column: "DefaultEnvelopeId1");

            migrationBuilder.CreateIndex(
                name: "IX_Budgets_TitheEnvelopeId",
                table: "Budgets",
                column: "TitheEnvelopeId",
                unique: true,
                filter: "[TitheEnvelopeId] IS NOT NULL");

            migrationBuilder.AddForeignKey(
                name: "FK_Budgets_Envelopes_DefaultEnvelopeId1",
                table: "Budgets",
                column: "DefaultEnvelopeId1",
                principalTable: "Envelopes",
                principalColumn: "Id");
        }
    }
}
