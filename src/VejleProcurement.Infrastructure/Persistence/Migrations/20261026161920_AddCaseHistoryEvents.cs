using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VejleProcurement.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddCaseHistoryEvents : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "CaseHistoryEvents",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    OccurredAtUtc = table.Column<DateTimeOffset>(type: "TEXT", nullable: false),
                    EventType = table.Column<string>(type: "TEXT", maxLength: 80, nullable: false),
                    PreviousStatus = table.Column<string>(type: "TEXT", maxLength: 48, nullable: true),
                    NewStatus = table.Column<string>(type: "TEXT", maxLength: 48, nullable: false),
                    ActorRole = table.Column<string>(type: "TEXT", maxLength: 80, nullable: false),
                    CaseId = table.Column<Guid>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CaseHistoryEvents", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CaseHistoryEvents_ProcurementCases_CaseId",
                        column: x => x.CaseId,
                        principalTable: "ProcurementCases",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_CaseHistoryEvents_CaseId",
                table: "CaseHistoryEvents",
                column: "CaseId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CaseHistoryEvents");
        }
    }
}
