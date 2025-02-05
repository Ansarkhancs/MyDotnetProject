using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DAL.Migrations
{
    /// <inheritdoc />
    public partial class RenameSalesMainId : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "SalesMainId",
                table: "CustomerKatas",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_CustomerKatas_SalesMainId",
                table: "CustomerKatas",
                column: "SalesMainId");

            migrationBuilder.AddForeignKey(
                name: "FK_CustomerKatas_SalesMains_SalesMainId",
                table: "CustomerKatas",
                column: "SalesMainId",
                principalTable: "SalesMains",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CustomerKatas_SalesMains_SalesMainId",
                table: "CustomerKatas");

            migrationBuilder.DropIndex(
                name: "IX_CustomerKatas_SalesMainId",
                table: "CustomerKatas");

            migrationBuilder.DropColumn(
                name: "SalesMainId",
                table: "CustomerKatas");
        }
    }
}
