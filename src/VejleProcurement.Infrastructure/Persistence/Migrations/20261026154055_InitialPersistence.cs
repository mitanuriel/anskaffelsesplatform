using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace VejleProcurement.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class InitialPersistence : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ProcurementCases",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    CaseNumber = table.Column<string>(type: "TEXT", maxLength: 32, nullable: false),
                    ApplicantInitials = table.Column<string>(type: "TEXT", maxLength: 12, nullable: false),
                    SystemName = table.Column<string>(type: "TEXT", maxLength: 160, nullable: false),
                    Purpose = table.Column<string>(type: "TEXT", maxLength: 1000, nullable: false),
                    CreatedAtUtc = table.Column<DateTimeOffset>(type: "TEXT", nullable: false),
                    Status = table.Column<string>(type: "TEXT", maxLength: 48, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProcurementCases", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "RoutingRules",
                columns: table => new
                {
                    Key = table.Column<string>(type: "TEXT", maxLength: 80, nullable: false),
                    QuestionKey = table.Column<string>(type: "TEXT", maxLength: 80, nullable: false),
                    ExpectedValue = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    TargetRole = table.Column<string>(type: "TEXT", maxLength: 40, nullable: false),
                    TaskTitle = table.Column<string>(type: "TEXT", maxLength: 160, nullable: false),
                    DueDays = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RoutingRules", x => x.Key);
                });

            migrationBuilder.CreateTable(
                name: "ScreeningQuestions",
                columns: table => new
                {
                    Key = table.Column<string>(type: "TEXT", maxLength: 80, nullable: false),
                    Text = table.Column<string>(type: "TEXT", maxLength: 500, nullable: false),
                    SortOrder = table.Column<int>(type: "INTEGER", nullable: false),
                    IsActive = table.Column<bool>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ScreeningQuestions", x => x.Key);
                });

            migrationBuilder.InsertData(
                table: "RoutingRules",
                columns: new[] { "Key", "DueDays", "ExpectedValue", "QuestionKey", "TargetRole", "TaskTitle" },
                values: new object[,]
                {
                    { "budget-threshold", 10, "Yes", "exceeds-demo-budget-threshold", "Finance", "Finance review" },
                    { "external-supplier", 10, "Yes", "uses-external-supplier", "Procurement", "Procurement review" },
                    { "personal-data", 10, "Yes", "processes-personal-data", "Gdpr", "GDPR review" },
                    { "sensitive-data", 7, "Yes", "processes-sensitive-data", "ItSecurity", "IT Security review" }
                });

            migrationBuilder.InsertData(
                table: "ScreeningQuestions",
                columns: new[] { "Key", "IsActive", "SortOrder", "Text" },
                values: new object[,]
                {
                    { "exceeds-demo-budget-threshold", true, 40, "Does the expected cost exceed the demo threshold?" },
                    { "processes-personal-data", true, 10, "Does the solution process personal data?" },
                    { "processes-sensitive-data", true, 20, "Does the solution process confidential or sensitive information?" },
                    { "uses-external-supplier", true, 30, "Is an external supplier involved?" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_ProcurementCases_CaseNumber",
                table: "ProcurementCases",
                column: "CaseNumber",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ProcurementCases");

            migrationBuilder.DropTable(
                name: "RoutingRules");

            migrationBuilder.DropTable(
                name: "ScreeningQuestions");
        }
    }
}
