using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BudgetApi.Migrations
{
    /// <inheritdoc />
    public partial class UpdatedUserBudgetRelation4 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Budgets_TitheEnvelopeID",
                table: "Budgets");

            migrationBuilder.CreateIndex(
                name: "IX_Budgets_TitheEnvelopeID",
                table: "Budgets",
                column: "TitheEnvelopeID",
                unique: true,
                filter: "[TitheEnvelopeID] IS NOT NULL");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Budgets_TitheEnvelopeID",
                table: "Budgets");

            migrationBuilder.CreateIndex(
                name: "IX_Budgets_TitheEnvelopeID",
                table: "Budgets",
                column: "TitheEnvelopeID");
        }
    }
}
