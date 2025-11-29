using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ProgressHub.Migrations
{
    /// <inheritdoc />
    public partial class nullableForGoalAchieverIdPropMIG2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Goals_Achievers_AchieverId",
                table: "Goals");

            migrationBuilder.DropForeignKey(
                name: "FK_Goals_visitors_VisitorId",
                table: "Goals");

            migrationBuilder.AlterColumn<string>(
                name: "VisitorId",
                table: "Goals",
                type: "nvarchar(450)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AlterColumn<int>(
                name: "AchieverId",
                table: "Goals",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddForeignKey(
                name: "FK_Goals_Achievers_AchieverId",
                table: "Goals",
                column: "AchieverId",
                principalTable: "Achievers",
                principalColumn: "AchieverId");

            migrationBuilder.AddForeignKey(
                name: "FK_Goals_visitors_VisitorId",
                table: "Goals",
                column: "VisitorId",
                principalTable: "visitors",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Goals_Achievers_AchieverId",
                table: "Goals");

            migrationBuilder.DropForeignKey(
                name: "FK_Goals_visitors_VisitorId",
                table: "Goals");

            migrationBuilder.AlterColumn<string>(
                name: "VisitorId",
                table: "Goals",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "AchieverId",
                table: "Goals",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Goals_Achievers_AchieverId",
                table: "Goals",
                column: "AchieverId",
                principalTable: "Achievers",
                principalColumn: "AchieverId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Goals_visitors_VisitorId",
                table: "Goals",
                column: "VisitorId",
                principalTable: "visitors",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
