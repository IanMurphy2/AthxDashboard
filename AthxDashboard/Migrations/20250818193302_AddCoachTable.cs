using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AthxDashboard.Migrations
{
    /// <inheritdoc />
    public partial class AddCoachTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "CoachId",
                table: "Athletes",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CoachOf",
                table: "Athletes",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Discriminator",
                table: "Athletes",
                type: "nvarchar(8)",
                maxLength: 8,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<decimal>(
                name: "PaymentAmount",
                table: "Athletes",
                type: "decimal(18,2)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "PaymentPeriodity",
                table: "Athletes",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Sports",
                table: "Athletes",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "[]");

            migrationBuilder.CreateIndex(
                name: "IX_Athletes_CoachId",
                table: "Athletes",
                column: "CoachId");

            migrationBuilder.AddForeignKey(
                name: "FK_Athletes_Athletes_CoachId",
                table: "Athletes",
                column: "CoachId",
                principalTable: "Athletes",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Athletes_Athletes_CoachId",
                table: "Athletes");

            migrationBuilder.DropIndex(
                name: "IX_Athletes_CoachId",
                table: "Athletes");

            migrationBuilder.DropColumn(
                name: "CoachId",
                table: "Athletes");

            migrationBuilder.DropColumn(
                name: "CoachOf",
                table: "Athletes");

            migrationBuilder.DropColumn(
                name: "Discriminator",
                table: "Athletes");

            migrationBuilder.DropColumn(
                name: "PaymentAmount",
                table: "Athletes");

            migrationBuilder.DropColumn(
                name: "PaymentPeriodity",
                table: "Athletes");

            migrationBuilder.DropColumn(
                name: "Sports",
                table: "Athletes");
        }
    }
}
