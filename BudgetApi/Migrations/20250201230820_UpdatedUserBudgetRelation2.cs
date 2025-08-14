using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BudgetApi.Migrations
{
    /// <inheritdoc />
    public partial class UpdatedUserBudgetRelation2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Plans_Envelopes_EnvelopeID",
                table: "Plans");

            migrationBuilder.AddForeignKey(
                name: "FK_Plans_Envelopes_EnvelopeID",
                table: "Plans",
                column: "EnvelopeID",
                principalTable: "Envelopes",
                principalColumn: "ID",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Plans_Envelopes_EnvelopeID",
                table: "Plans");

            migrationBuilder.AddForeignKey(
                name: "FK_Plans_Envelopes_EnvelopeID",
                table: "Plans",
                column: "EnvelopeID",
                principalTable: "Envelopes",
                principalColumn: "ID",
                onDelete: ReferentialAction.NoAction);
        }
    }
}
