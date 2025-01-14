using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DAL.Migrations
{
    /// <inheritdoc />
    public partial class addPOdetailf : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "MainId",
                table: "PODetails",
                newName: "POMainId");

            migrationBuilder.CreateIndex(
                name: "IX_PODetails_POMainId",
                table: "PODetails",
                column: "POMainId");

            migrationBuilder.AddForeignKey(
                name: "FK_PODetails_POMains_POMainId",
                table: "PODetails",
                column: "POMainId",
                principalTable: "POMains",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PODetails_POMains_POMainId",
                table: "PODetails");

            migrationBuilder.DropIndex(
                name: "IX_PODetails_POMainId",
                table: "PODetails");

            migrationBuilder.RenameColumn(
                name: "POMainId",
                table: "PODetails",
                newName: "MainId");
        }
    }
}
