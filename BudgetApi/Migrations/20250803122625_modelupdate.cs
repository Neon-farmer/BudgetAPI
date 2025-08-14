using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BudgetApi.Migrations
{
    /// <inheritdoc />
    public partial class modelupdate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Transactions_Envelopes_EnvelopeId",
                table: "Transactions");

            migrationBuilder.RenameColumn(
                name: "ID",
                table: "Transactions",
                newName: "Id");

            migrationBuilder.AlterColumn<int>(
                name: "EnvelopeId",
                table: "Transactions",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddColumn<int>(
                name: "DefaultEnvelopeId",
                table: "Budgets",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "DefaultEnvelopeId1",
                table: "Budgets",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TithePercentage",
                table: "Budgets",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Budgets_DefaultEnvelopeId1",
                table: "Budgets",
                column: "DefaultEnvelopeId1");

            migrationBuilder.AddForeignKey(
                name: "FK_Budgets_Envelopes_DefaultEnvelopeId1",
                table: "Budgets",
                column: "DefaultEnvelopeId1",
                principalTable: "Envelopes",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Transactions_Envelopes_EnvelopeId",
                table: "Transactions",
                column: "EnvelopeId",
                principalTable: "Envelopes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Budgets_Envelopes_DefaultEnvelopeId1",
                table: "Budgets");

            migrationBuilder.DropForeignKey(
                name: "FK_Transactions_Envelopes_EnvelopeId",
                table: "Transactions");

            migrationBuilder.DropIndex(
                name: "IX_Budgets_DefaultEnvelopeId1",
                table: "Budgets");

            migrationBuilder.DropColumn(
                name: "DefaultEnvelopeId",
                table: "Budgets");

            migrationBuilder.DropColumn(
                name: "DefaultEnvelopeId1",
                table: "Budgets");

            migrationBuilder.DropColumn(
                name: "TithePercentage",
                table: "Budgets");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "Transactions",
                newName: "ID");

            migrationBuilder.AlterColumn<int>(
                name: "EnvelopeId",
                table: "Transactions",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddForeignKey(
                name: "FK_Transactions_Envelopes_EnvelopeId",
                table: "Transactions",
                column: "EnvelopeId",
                principalTable: "Envelopes",
                principalColumn: "Id");
        }
    }
}
