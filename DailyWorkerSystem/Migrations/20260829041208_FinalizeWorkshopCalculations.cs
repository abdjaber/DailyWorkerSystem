using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DailyWorkerSystem.Migrations
{
    /// <inheritdoc />
    public partial class FinalizeWorkshopCalculations : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Workers_Workshops_WorkshopId",
                table: "Workers");

            migrationBuilder.DropForeignKey(
                name: "FK_WorkRecords_Workshops_WorkshopId",
                table: "WorkRecords");

            migrationBuilder.DropColumn(
                name: "CompanyTotal",
                table: "Workshops");

            migrationBuilder.DropColumn(
                name: "WorkerTotal",
                table: "Workshops");

            migrationBuilder.AlterColumn<int>(
                name: "WorkshopId",
                table: "WorkRecords",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<int>(
                name: "WorkshopId",
                table: "Workers",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Workers_Workshops_WorkshopId",
                table: "Workers",
                column: "WorkshopId",
                principalTable: "Workshops",
                principalColumn: "WorkshopId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_WorkRecords_Workshops_WorkshopId",
                table: "WorkRecords",
                column: "WorkshopId",
                principalTable: "Workshops",
                principalColumn: "WorkshopId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Workers_Workshops_WorkshopId",
                table: "Workers");

            migrationBuilder.DropForeignKey(
                name: "FK_WorkRecords_Workshops_WorkshopId",
                table: "WorkRecords");

            migrationBuilder.AddColumn<decimal>(
                name: "CompanyTotal",
                table: "Workshops",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "WorkerTotal",
                table: "Workshops",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AlterColumn<int>(
                name: "WorkshopId",
                table: "WorkRecords",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "WorkshopId",
                table: "Workers",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddForeignKey(
                name: "FK_Workers_Workshops_WorkshopId",
                table: "Workers",
                column: "WorkshopId",
                principalTable: "Workshops",
                principalColumn: "WorkshopId");

            migrationBuilder.AddForeignKey(
                name: "FK_WorkRecords_Workshops_WorkshopId",
                table: "WorkRecords",
                column: "WorkshopId",
                principalTable: "Workshops",
                principalColumn: "WorkshopId",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
