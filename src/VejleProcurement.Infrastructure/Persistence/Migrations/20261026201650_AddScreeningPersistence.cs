using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VejleProcurement.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddScreeningPersistence : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ScreeningSessions",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    CaseId = table.Column<Guid>(type: "TEXT", nullable: false),
                    StartedAtUtc = table.Column<DateTimeOffset>(type: "TEXT", nullable: false),
                    CompletedAtUtc = table.Column<DateTimeOffset>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ScreeningSessions", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ScreeningResponses",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    QuestionKey = table.Column<string>(type: "TEXT", maxLength: 80, nullable: false),
                    Value = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    Comment = table.Column<string>(type: "TEXT", maxLength: 1000, nullable: true),
                    SavedAtUtc = table.Column<DateTimeOffset>(type: "TEXT", nullable: false),
                    ScreeningSessionId = table.Column<Guid>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ScreeningResponses", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ScreeningResponses_ScreeningSessions_ScreeningSessionId",
                        column: x => x.ScreeningSessionId,
                        principalTable: "ScreeningSessions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ScreeningResponses_ScreeningSessionId_QuestionKey",
                table: "ScreeningResponses",
                columns: new[] { "ScreeningSessionId", "QuestionKey" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ScreeningSessions_CaseId",
                table: "ScreeningSessions",
                column: "CaseId",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ScreeningResponses");

            migrationBuilder.DropTable(
                name: "ScreeningSessions");
        }
    }
}
