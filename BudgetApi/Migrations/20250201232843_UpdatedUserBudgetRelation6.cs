using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BudgetApi.Migrations
{
    /// <inheritdoc />
    public partial class UpdatedUserBudgetRelation6 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Transactions_Budgets_BudgetID",
                table: "Transactions");

            migrationBuilder.AddForeignKey(
                name: "FK_Transactions_Budgets_BudgetID",
                table: "Transactions",
                column: "BudgetID",
                principalTable: "Budgets",
                principalColumn: "ID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Transactions_Budgets_BudgetID",
                table: "Transactions");

            migrationBuilder.AddForeignKey(
                name: "FK_Transactions_Budgets_BudgetID",
                table: "Transactions",
                column: "BudgetID",
                principalTable: "Budgets",
                principalColumn: "ID",
                onDelete: ReferentialAction.NoAction);
        }
    }
}
