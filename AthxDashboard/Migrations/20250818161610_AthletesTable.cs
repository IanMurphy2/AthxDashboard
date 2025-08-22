using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AthxDashboard.Migrations
{
    /// <inheritdoc />
    public partial class AthletesTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "PersonalRecords",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Bench = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    Squat = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    Deadlift = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    PullUps = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    OverHeadPress = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    Row = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    Dips = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    OneKm = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    FiveKm = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    TenKm = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    HalfMarathon = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    Marathon = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    Hundred = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    Thousand = table.Column<decimal>(type: "decimal(18,2)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PersonalRecords", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Athletes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Mail = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    User = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Number = table.Column<int>(type: "int", nullable: true),
                    Gender = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Height = table.Column<int>(type: "int", nullable: true),
                    Weight = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    PersonalRecordsId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Athletes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Athletes_PersonalRecords_PersonalRecordsId",
                        column: x => x.PersonalRecordsId,
                        principalTable: "PersonalRecords",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_Athletes_PersonalRecordsId",
                table: "Athletes",
                column: "PersonalRecordsId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Athletes");

            migrationBuilder.DropTable(
                name: "PersonalRecords");
        }
    }
}
