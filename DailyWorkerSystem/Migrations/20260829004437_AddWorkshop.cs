using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DailyWorkerSystem.Migrations
{
    /// <inheritdoc />
    public partial class AddWorkshop : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "WorkshopId",
                table: "WorkRecords",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "WorkshopId",
                table: "Workers",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "Workshops",
                columns: table => new
                {
                    WorkshopId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    WorkshopName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CompanyTotal = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    WorkerTotal = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Workshops", x => x.WorkshopId);
                });

            migrationBuilder.CreateIndex(
                name: "IX_WorkRecords_WorkerId",
                table: "WorkRecords",
                column: "WorkerId");

            migrationBuilder.CreateIndex(
                name: "IX_WorkRecords_WorkshopId",
                table: "WorkRecords",
                column: "WorkshopId");

            migrationBuilder.CreateIndex(
                name: "IX_Workers_WorkshopId",
                table: "Workers",
                column: "WorkshopId");

            migrationBuilder.AddForeignKey(
                name: "FK_Workers_Workshops_WorkshopId",
                table: "Workers",
                column: "WorkshopId",
                principalTable: "Workshops",
                principalColumn: "WorkshopId");

            migrationBuilder.AddForeignKey(
                name: "FK_WorkRecords_Workers_WorkerId",
                table: "WorkRecords",
                column: "WorkerId",
                principalTable: "Workers",
                principalColumn: "WorkerId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_WorkRecords_Workshops_WorkshopId",
                table: "WorkRecords",
                column: "WorkshopId",
                principalTable: "Workshops",
                principalColumn: "WorkshopId",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Workers_Workshops_WorkshopId",
                table: "Workers");

            migrationBuilder.DropForeignKey(
                name: "FK_WorkRecords_Workers_WorkerId",
                table: "WorkRecords");

            migrationBuilder.DropForeignKey(
                name: "FK_WorkRecords_Workshops_WorkshopId",
                table: "WorkRecords");

            migrationBuilder.DropTable(
                name: "Workshops");

            migrationBuilder.DropIndex(
                name: "IX_WorkRecords_WorkerId",
                table: "WorkRecords");

            migrationBuilder.DropIndex(
                name: "IX_WorkRecords_WorkshopId",
                table: "WorkRecords");

            migrationBuilder.DropIndex(
                name: "IX_Workers_WorkshopId",
                table: "Workers");

            migrationBuilder.DropColumn(
                name: "WorkshopId",
                table: "WorkRecords");

            migrationBuilder.DropColumn(
                name: "WorkshopId",
                table: "Workers");
        }
    }
}
