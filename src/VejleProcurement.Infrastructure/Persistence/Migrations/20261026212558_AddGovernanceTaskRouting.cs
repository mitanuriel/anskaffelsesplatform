using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VejleProcurement.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddGovernanceTaskRouting : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ChecklistItemText",
                table: "RoutingRules",
                type: "TEXT",
                maxLength: 500,
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateTable(
                name: "GovernanceTasks",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    CaseId = table.Column<Guid>(type: "TEXT", nullable: false),
                    RuleKey = table.Column<string>(type: "TEXT", maxLength: 80, nullable: false),
                    Role = table.Column<string>(type: "TEXT", maxLength: 40, nullable: false),
                    Title = table.Column<string>(type: "TEXT", maxLength: 160, nullable: false),
                    DueDateUtc = table.Column<DateTimeOffset>(type: "TEXT", nullable: false),
                    Status = table.Column<string>(type: "TEXT", maxLength: 40, nullable: false),
                    CompletedAtUtc = table.Column<DateTimeOffset>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GovernanceTasks", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ChecklistItems",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    Text = table.Column<string>(type: "TEXT", maxLength: 500, nullable: false),
                    IsRequired = table.Column<bool>(type: "INTEGER", nullable: false),
                    IsComplete = table.Column<bool>(type: "INTEGER", nullable: false),
                    GovernanceTaskId = table.Column<Guid>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ChecklistItems", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ChecklistItems_GovernanceTasks_GovernanceTaskId",
                        column: x => x.GovernanceTaskId,
                        principalTable: "GovernanceTasks",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.UpdateData(
                table: "RoutingRules",
                keyColumn: "Key",
                keyValue: "budget-threshold",
                column: "ChecklistItemText",
                value: "Confirm funding and budget approval.");

            migrationBuilder.UpdateData(
                table: "RoutingRules",
                keyColumn: "Key",
                keyValue: "external-supplier",
                column: "ChecklistItemText",
                value: "Review the supplier and procurement route.");

            migrationBuilder.UpdateData(
                table: "RoutingRules",
                keyColumn: "Key",
                keyValue: "personal-data",
                column: "ChecklistItemText",
                value: "Assess whether a DPIA is required.");

            migrationBuilder.UpdateData(
                table: "RoutingRules",
                keyColumn: "Key",
                keyValue: "sensitive-data",
                column: "ChecklistItemText",
                value: "Review security classification and required controls.");

            migrationBuilder.CreateIndex(
                name: "IX_ChecklistItems_GovernanceTaskId",
                table: "ChecklistItems",
                column: "GovernanceTaskId");

            migrationBuilder.CreateIndex(
                name: "IX_GovernanceTasks_CaseId_RuleKey",
                table: "GovernanceTasks",
                columns: new[] { "CaseId", "RuleKey" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ChecklistItems");

            migrationBuilder.DropTable(
                name: "GovernanceTasks");

            migrationBuilder.DropColumn(
                name: "ChecklistItemText",
                table: "RoutingRules");
        }
    }
}
