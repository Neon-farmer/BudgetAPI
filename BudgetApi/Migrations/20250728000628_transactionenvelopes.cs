using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BudgetApi.Migrations
{
    /// <inheritdoc />
    public partial class transactionenvelopes : Migration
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
                name: "FK_Plans_Budgets_BudgetID",
                table: "Plans");

            migrationBuilder.DropForeignKey(
                name: "FK_Plans_Envelopes_EnvelopeID",
                table: "Plans");

            migrationBuilder.DropForeignKey(
                name: "FK_Transactions_Budgets_BudgetID",
                table: "Transactions");

            migrationBuilder.DropForeignKey(
                name: "FK_Transactions_Envelopes_EnvelopeID1",
                table: "Transactions");

            migrationBuilder.DropForeignKey(
                name: "FK_Transactions_Envelopes_EnvelopeID2",
                table: "Transactions");

            migrationBuilder.DropForeignKey(
                name: "FK_Users_Budgets_BudgetID",
                table: "Users");

            migrationBuilder.DropIndex(
                name: "IX_Transactions_EnvelopeID1",
                table: "Transactions");

            migrationBuilder.DropIndex(
                name: "IX_Budgets_TitheEnvelopeID",
                table: "Budgets");

            migrationBuilder.DropColumn(
                name: "EnvelopeID1",
                table: "Transactions");

            migrationBuilder.DropColumn(
                name: "Name",
                table: "Budgets");

            migrationBuilder.RenameColumn(
                name: "BudgetID",
                table: "Users",
                newName: "BudgetId");

            migrationBuilder.RenameColumn(
                name: "ID",
                table: "Users",
                newName: "Id");

            migrationBuilder.RenameIndex(
                name: "IX_Users_BudgetID",
                table: "Users",
                newName: "IX_Users_BudgetId");

            migrationBuilder.RenameColumn(
                name: "BudgetID",
                table: "Transactions",
                newName: "BudgetId");

            migrationBuilder.RenameColumn(
                name: "EnvelopeID2",
                table: "Transactions",
                newName: "EnvelopeId");

            migrationBuilder.RenameIndex(
                name: "IX_Transactions_BudgetID",
                table: "Transactions",
                newName: "IX_Transactions_BudgetId");

            migrationBuilder.RenameIndex(
                name: "IX_Transactions_EnvelopeID2",
                table: "Transactions",
                newName: "IX_Transactions_EnvelopeId");

            migrationBuilder.RenameColumn(
                name: "EnvelopeID",
                table: "Plans",
                newName: "EnvelopeId");

            migrationBuilder.RenameColumn(
                name: "BudgetID",
                table: "Plans",
                newName: "BudgetId");

            migrationBuilder.RenameIndex(
                name: "IX_Plans_EnvelopeID",
                table: "Plans",
                newName: "IX_Plans_EnvelopeId");

            migrationBuilder.RenameIndex(
                name: "IX_Plans_BudgetID",
                table: "Plans",
                newName: "IX_Plans_BudgetId");

            migrationBuilder.RenameColumn(
                name: "BudgetID",
                table: "Envelopes",
                newName: "BudgetId");

            migrationBuilder.RenameColumn(
                name: "ID",
                table: "Envelopes",
                newName: "Id");

            migrationBuilder.RenameIndex(
                name: "IX_Envelopes_BudgetID",
                table: "Envelopes",
                newName: "IX_Envelopes_BudgetId");

            migrationBuilder.RenameColumn(
                name: "TitheEnvelopeID",
                table: "Budgets",
                newName: "TitheEnvelopeId");

            migrationBuilder.RenameColumn(
                name: "ID",
                table: "Budgets",
                newName: "Id");

            migrationBuilder.AddColumn<int>(
                name: "Priority",
                table: "Plans",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<bool>(
                name: "TitheFeatureEnabled",
                table: "Budgets",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.CreateIndex(
                name: "IX_Budgets_TitheEnvelopeId",
                table: "Budgets",
                column: "TitheEnvelopeId",
                unique: true,
                filter: "[TitheEnvelopeId] IS NOT NULL");

            migrationBuilder.AddForeignKey(
                name: "FK_Budgets_Envelopes_TitheEnvelopeId",
                table: "Budgets",
                column: "TitheEnvelopeId",
                principalTable: "Envelopes",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Envelopes_Budgets_BudgetId",
                table: "Envelopes",
                column: "BudgetId",
                principalTable: "Budgets",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Plans_Budgets_BudgetId",
                table: "Plans",
                column: "BudgetId",
                principalTable: "Budgets",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Plans_Envelopes_EnvelopeId",
                table: "Plans",
                column: "EnvelopeId",
                principalTable: "Envelopes",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Transactions_Budgets_BudgetId",
                table: "Transactions",
                column: "BudgetId",
                principalTable: "Budgets",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Transactions_Envelopes_EnvelopeId",
                table: "Transactions",
                column: "EnvelopeId",
                principalTable: "Envelopes",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Users_Budgets_BudgetId",
                table: "Users",
                column: "BudgetId",
                principalTable: "Budgets",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Budgets_Envelopes_TitheEnvelopeId",
                table: "Budgets");

            migrationBuilder.DropForeignKey(
                name: "FK_Envelopes_Budgets_BudgetId",
                table: "Envelopes");

            migrationBuilder.DropForeignKey(
                name: "FK_Plans_Budgets_BudgetId",
                table: "Plans");

            migrationBuilder.DropForeignKey(
                name: "FK_Plans_Envelopes_EnvelopeId",
                table: "Plans");

            migrationBuilder.DropForeignKey(
                name: "FK_Transactions_Budgets_BudgetId",
                table: "Transactions");

            migrationBuilder.DropForeignKey(
                name: "FK_Transactions_Envelopes_EnvelopeId",
                table: "Transactions");

            migrationBuilder.DropForeignKey(
                name: "FK_Users_Budgets_BudgetId",
                table: "Users");

            migrationBuilder.DropIndex(
                name: "IX_Budgets_TitheEnvelopeId",
                table: "Budgets");

            migrationBuilder.DropColumn(
                name: "Priority",
                table: "Plans");

            migrationBuilder.DropColumn(
                name: "TitheFeatureEnabled",
                table: "Budgets");

            migrationBuilder.RenameColumn(
                name: "BudgetId",
                table: "Users",
                newName: "BudgetID");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "Users",
                newName: "ID");

            migrationBuilder.RenameIndex(
                name: "IX_Users_BudgetId",
                table: "Users",
                newName: "IX_Users_BudgetID");

            migrationBuilder.RenameColumn(
                name: "BudgetId",
                table: "Transactions",
                newName: "BudgetID");

            migrationBuilder.RenameColumn(
                name: "EnvelopeId",
                table: "Transactions",
                newName: "EnvelopeID2");

            migrationBuilder.RenameIndex(
                name: "IX_Transactions_BudgetId",
                table: "Transactions",
                newName: "IX_Transactions_BudgetID");

            migrationBuilder.RenameIndex(
                name: "IX_Transactions_EnvelopeId",
                table: "Transactions",
                newName: "IX_Transactions_EnvelopeID2");

            migrationBuilder.RenameColumn(
                name: "EnvelopeId",
                table: "Plans",
                newName: "EnvelopeID");

            migrationBuilder.RenameColumn(
                name: "BudgetId",
                table: "Plans",
                newName: "BudgetID");

            migrationBuilder.RenameIndex(
                name: "IX_Plans_EnvelopeId",
                table: "Plans",
                newName: "IX_Plans_EnvelopeID");

            migrationBuilder.RenameIndex(
                name: "IX_Plans_BudgetId",
                table: "Plans",
                newName: "IX_Plans_BudgetID");

            migrationBuilder.RenameColumn(
                name: "BudgetId",
                table: "Envelopes",
                newName: "BudgetID");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "Envelopes",
                newName: "ID");

            migrationBuilder.RenameIndex(
                name: "IX_Envelopes_BudgetId",
                table: "Envelopes",
                newName: "IX_Envelopes_BudgetID");

            migrationBuilder.RenameColumn(
                name: "TitheEnvelopeId",
                table: "Budgets",
                newName: "TitheEnvelopeID");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "Budgets",
                newName: "ID");

            migrationBuilder.AddColumn<int>(
                name: "EnvelopeID1",
                table: "Transactions",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Name",
                table: "Budgets",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateIndex(
                name: "IX_Transactions_EnvelopeID1",
                table: "Transactions",
                column: "EnvelopeID1");

            migrationBuilder.CreateIndex(
                name: "IX_Budgets_TitheEnvelopeID",
                table: "Budgets",
                column: "TitheEnvelopeID",
                unique: true,
                filter: "[TitheEnvelopeID] IS NOT NULL");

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
                name: "FK_Plans_Budgets_BudgetID",
                table: "Plans",
                column: "BudgetID",
                principalTable: "Budgets",
                principalColumn: "ID",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Plans_Envelopes_EnvelopeID",
                table: "Plans",
                column: "EnvelopeID",
                principalTable: "Envelopes",
                principalColumn: "ID");

            migrationBuilder.AddForeignKey(
                name: "FK_Transactions_Budgets_BudgetID",
                table: "Transactions",
                column: "BudgetID",
                principalTable: "Budgets",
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
    }
}
