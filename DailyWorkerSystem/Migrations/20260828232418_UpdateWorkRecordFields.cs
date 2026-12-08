using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DailyWorkerSystem.Migrations
{
    /// <inheritdoc />
    public partial class UpdateWorkRecordFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "CompanyIncrease",
                table: "WorkRecords",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "CompanyDecrease",
                table: "WorkRecords",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "WorkerIncrease",
                table: "WorkRecords",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "WorkerDecrease",
                table: "WorkRecords",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<string>(
                name: "Notes",
                table: "WorkRecords",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CompanyIncrease",
                table: "WorkRecords");

            migrationBuilder.DropColumn(
                name: "CompanyDecrease",
                table: "WorkRecords");

            migrationBuilder.DropColumn(
                name: "WorkerIncrease",
                table: "WorkRecords");

            migrationBuilder.DropColumn(
                name: "WorkerDecrease",
                table: "WorkRecords");

            migrationBuilder.DropColumn(
                name: "Notes",
                table: "WorkRecords");
        }
    }
}