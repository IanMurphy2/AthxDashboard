using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AthxDashboard.Migrations
{
    /// <inheritdoc />
    public partial class separateTables : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Athletes_Athletes_CoachId",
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

            migrationBuilder.CreateTable(
                name: "Coaches",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false),
                    PaymentPeriodity = table.Column<int>(type: "int", nullable: true),
                    PaymentAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    CoachOf = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Coaches", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Coaches_Athletes_Id",
                        column: x => x.Id,
                        principalTable: "Athletes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.AddForeignKey(
                name: "FK_Athletes_Coaches_CoachId",
                table: "Athletes",
                column: "CoachId",
                principalTable: "Coaches",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Athletes_Coaches_CoachId",
                table: "Athletes");

            migrationBuilder.DropTable(
                name: "Coaches");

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

            migrationBuilder.AddForeignKey(
                name: "FK_Athletes_Athletes_CoachId",
                table: "Athletes",
                column: "CoachId",
                principalTable: "Athletes",
                principalColumn: "Id");
        }
    }
}
