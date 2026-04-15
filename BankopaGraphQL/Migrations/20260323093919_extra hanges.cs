using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BankopaGraphQL.Migrations
{
    /// <inheritdoc />
    public partial class extrahanges : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_JournalPLs_Journals_PoId",
                table: "JournalPLs");

            migrationBuilder.DropForeignKey(
                name: "FK_PoDetails_Journals_PoId",
                table: "PoDetails");

            migrationBuilder.DropForeignKey(
                name: "FK_PoDetails_POQs_POQId",
                table: "PoDetails");

            migrationBuilder.DropIndex(
                name: "IX_PoDetails_PoId",
                table: "PoDetails");

            migrationBuilder.DropIndex(
                name: "IX_JournalPLs_PoId",
                table: "JournalPLs");

            migrationBuilder.DropColumn(
                name: "PoId",
                table: "PoDetails");

            migrationBuilder.DropColumn(
                name: "PoId",
                table: "JournalPLs");

            migrationBuilder.RenameColumn(
                name: "POQId",
                table: "PoDetails",
                newName: "JournalId");

            migrationBuilder.RenameIndex(
                name: "IX_PoDetails_POQId",
                table: "PoDetails",
                newName: "IX_PoDetails_JournalId");

            migrationBuilder.AddColumn<int>(
                name: "JournalId",
                table: "JournalPLs",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_JournalPLs_JournalId",
                table: "JournalPLs",
                column: "JournalId");

            migrationBuilder.AddForeignKey(
                name: "FK_JournalPLs_Journals_JournalId",
                table: "JournalPLs",
                column: "JournalId",
                principalTable: "Journals",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_PoDetails_Journals_JournalId",
                table: "PoDetails",
                column: "JournalId",
                principalTable: "Journals",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_JournalPLs_Journals_JournalId",
                table: "JournalPLs");

            migrationBuilder.DropForeignKey(
                name: "FK_PoDetails_Journals_JournalId",
                table: "PoDetails");

            migrationBuilder.DropIndex(
                name: "IX_JournalPLs_JournalId",
                table: "JournalPLs");

            migrationBuilder.DropColumn(
                name: "JournalId",
                table: "JournalPLs");

            migrationBuilder.RenameColumn(
                name: "JournalId",
                table: "PoDetails",
                newName: "POQId");

            migrationBuilder.RenameIndex(
                name: "IX_PoDetails_JournalId",
                table: "PoDetails",
                newName: "IX_PoDetails_POQId");

            migrationBuilder.AddColumn<int>(
                name: "PoId",
                table: "PoDetails",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "PoId",
                table: "JournalPLs",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_PoDetails_PoId",
                table: "PoDetails",
                column: "PoId");

            migrationBuilder.CreateIndex(
                name: "IX_JournalPLs_PoId",
                table: "JournalPLs",
                column: "PoId");

            migrationBuilder.AddForeignKey(
                name: "FK_JournalPLs_Journals_PoId",
                table: "JournalPLs",
                column: "PoId",
                principalTable: "Journals",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_PoDetails_Journals_PoId",
                table: "PoDetails",
                column: "PoId",
                principalTable: "Journals",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_PoDetails_POQs_POQId",
                table: "PoDetails",
                column: "POQId",
                principalTable: "POQs",
                principalColumn: "Id");
        }
    }
}
