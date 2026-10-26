using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VejleProcurement.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddCaseIntakeDetails : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "Budget",
                table: "ProcurementCases",
                type: "TEXT",
                precision: 18,
                scale: 2,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DataCategories",
                table: "ProcurementCases",
                type: "TEXT",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DepartmentLocation",
                table: "ProcurementCases",
                type: "TEXT",
                maxLength: 160,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Supplier",
                table: "ProcurementCases",
                type: "TEXT",
                maxLength: 160,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Timeline",
                table: "ProcurementCases",
                type: "TEXT",
                maxLength: 200,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Budget",
                table: "ProcurementCases");

            migrationBuilder.DropColumn(
                name: "DataCategories",
                table: "ProcurementCases");

            migrationBuilder.DropColumn(
                name: "DepartmentLocation",
                table: "ProcurementCases");

            migrationBuilder.DropColumn(
                name: "Supplier",
                table: "ProcurementCases");

            migrationBuilder.DropColumn(
                name: "Timeline",
                table: "ProcurementCases");
        }
    }
}
