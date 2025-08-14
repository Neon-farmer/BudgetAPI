using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BudgetApi.Migrations
{
    /// <inheritdoc />
    public partial class UpdatedUserBudgetRelation5 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Budgets_Envelopes_TitheEnvelopeID",
                table: "Budgets");

            migrationBuilder.DropForeignKey(
                name: "FK_Envelopes_Budgets_BudgetID",
                table: "Envelopes");

            migrationBuilder.DropForeignKey(
                name: "FK_Plans_Envelopes_EnvelopeID",
                table: "Plans");

            migrationBuilder.DropForeignKey(
                name: "FK_Transactions_Envelopes_EnvelopeID1",
                table: "Transactions");

            migrationBuilder.DropForeignKey(
                name: "FK_Transactions_Envelopes_EnvelopeID2",
                table: "Transactions");

            migrationBuilder.DropForeignKey(
                name: "FK_Users_Budgets_BudgetID",
                table: "Users");

            migrationBuilder.AddForeignKey(
                name: "FK_Budgets_Envelopes_TitheEnvelopeID",
                table: "Budgets",
                column: "TitheEnvelopeID",
                principalTable: "Envelopes",
                principalColumn: "ID");

            migrationBuilder.AddForeignKey(
                name: "FK_Envelopes_Budgets_BudgetID",
                table: "Envelopes",
                column: "BudgetID",
                principalTable: "Budgets",
                principalColumn: "ID");

            migrationBuilder.AddForeignKey(
                name: "FK_Plans_Envelopes_EnvelopeID",
                table: "Plans",
                column: "EnvelopeID",
                principalTable: "Envelopes",
                principalColumn: "ID");

            migrationBuilder.AddForeignKey(
                name: "FK_Transactions_Envelopes_EnvelopeID1",
                table: "Transactions",
                column: "EnvelopeID1",
                principalTable: "Envelopes",
                principalColumn: "ID");

            migrationBuilder.AddForeignKey(
                name: "FK_Transactions_Envelopes_EnvelopeID2",
                table: "Transactions",
                column: "EnvelopeID2",
                principalTable: "Envelopes",
                principalColumn: "ID");

            migrationBuilder.AddForeignKey(
                name: "FK_Users_Budgets_BudgetID",
                table: "Users",
                column: "BudgetID",
                principalTable: "Budgets",
                principalColumn: "ID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Budgets_Envelopes_TitheEnvelopeID",
                table: "Budgets");

            migrationBuilder.DropForeignKey(
                name: "FK_Envelopes_Budgets_BudgetID",
                table: "Envelopes");

            migrationBuilder.DropForeignKey(
                name: "FK_Plans_Envelopes_EnvelopeID",
                table: "Plans");

            migrationBuilder.DropForeignKey(
                name: "FK_Transactions_Envelopes_EnvelopeID1",
                table: "Transactions");

            migrationBuilder.DropForeignKey(
                name: "FK_Transactions_Envelopes_EnvelopeID2",
                table: "Transactions");

            migrationBuilder.DropForeignKey(
                name: "FK_Users_Budgets_BudgetID",
                table: "Users");

            migrationBuilder.AddForeignKey(
                name: "FK_Budgets_Envelopes_TitheEnvelopeID",
                table: "Budgets",
                column: "TitheEnvelopeID",
                principalTable: "Envelopes",
                principalColumn: "ID",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Envelopes_Budgets_BudgetID",
                table: "Envelopes",
                column: "BudgetID",
                principalTable: "Budgets",
                principalColumn: "ID",
                onDelete: ReferentialAction.NoAction);

            migrationBuilder.AddForeignKey(
                name: "FK_Plans_Envelopes_EnvelopeID",
                table: "Plans",
                column: "EnvelopeID",
                principalTable: "Envelopes",
                principalColumn: "ID",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Transactions_Envelopes_EnvelopeID1",
                table: "Transactions",
                column: "EnvelopeID1",
                principalTable: "Envelopes",
                principalColumn: "ID",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Transactions_Envelopes_EnvelopeID2",
                table: "Transactions",
                column: "EnvelopeID2",
                principalTable: "Envelopes",
                principalColumn: "ID",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Users_Budgets_BudgetID",
                table: "Users",
                column: "BudgetID",
                principalTable: "Budgets",
                principalColumn: "ID",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
