using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ProgressHub.Migrations
{
    /// <inheritdoc />
    public partial class VisitorsMIG : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "VisitorId",
                table: "Goals",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateTable(
                name: "visitors",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_visitors", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Goals_VisitorId",
                table: "Goals",
                column: "VisitorId");

            migrationBuilder.AddForeignKey(
                name: "FK_Goals_visitors_VisitorId",
                table: "Goals",
                column: "VisitorId",
                principalTable: "visitors",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Goals_visitors_VisitorId",
                table: "Goals");

            migrationBuilder.DropTable(
                name: "visitors");

            migrationBuilder.DropIndex(
                name: "IX_Goals_VisitorId",
                table: "Goals");

            migrationBuilder.DropColumn(
                name: "VisitorId",
                table: "Goals");
        }
    }
}
