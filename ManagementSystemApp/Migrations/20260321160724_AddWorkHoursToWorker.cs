using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ManagementSystemApp.Migrations
{
    /// <inheritdoc />
    public partial class AddWorkHoursToWorker : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<TimeSpan>(
                name: "WorkEnd",
                table: "Workers",
                type: "time(6)",
                nullable: false,
                defaultValue: new TimeSpan(0, 0, 0, 0, 0));

            migrationBuilder.AddColumn<TimeSpan>(
                name: "WorkStart",
                table: "Workers",
                type: "time(6)",
                nullable: false,
                defaultValue: new TimeSpan(0, 0, 0, 0, 0));

            migrationBuilder.AddColumn<int>(
                name: "WorkerId1",
                table: "ProjectWorkers",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "WorkLogs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    ProjectWorkerId = table.Column<int>(type: "int", nullable: false),
                    Date = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    Hours = table.Column<double>(type: "double", nullable: false),
                    Description = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WorkLogs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_WorkLogs_ProjectWorkers_ProjectWorkerId",
                        column: x => x.ProjectWorkerId,
                        principalTable: "ProjectWorkers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.UpdateData(
                table: "Workers",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "WorkEnd", "WorkStart" },
                values: new object[] { new TimeSpan(0, 0, 0, 0, 0), new TimeSpan(0, 0, 0, 0, 0) });

            migrationBuilder.UpdateData(
                table: "Workers",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "WorkEnd", "WorkStart" },
                values: new object[] { new TimeSpan(0, 0, 0, 0, 0), new TimeSpan(0, 0, 0, 0, 0) });

            migrationBuilder.UpdateData(
                table: "Workers",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "WorkEnd", "WorkStart" },
                values: new object[] { new TimeSpan(0, 0, 0, 0, 0), new TimeSpan(0, 0, 0, 0, 0) });

            migrationBuilder.CreateIndex(
                name: "IX_ProjectWorkers_WorkerId1",
                table: "ProjectWorkers",
                column: "WorkerId1");

            migrationBuilder.CreateIndex(
                name: "IX_WorkLogs_ProjectWorkerId",
                table: "WorkLogs",
                column: "ProjectWorkerId");

            migrationBuilder.AddForeignKey(
                name: "FK_ProjectWorkers_Workers_WorkerId1",
                table: "ProjectWorkers",
                column: "WorkerId1",
                principalTable: "Workers",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ProjectWorkers_Workers_WorkerId1",
                table: "ProjectWorkers");

            migrationBuilder.DropTable(
                name: "WorkLogs");

            migrationBuilder.DropIndex(
                name: "IX_ProjectWorkers_WorkerId1",
                table: "ProjectWorkers");

            migrationBuilder.DropColumn(
                name: "WorkEnd",
                table: "Workers");

            migrationBuilder.DropColumn(
                name: "WorkStart",
                table: "Workers");

            migrationBuilder.DropColumn(
                name: "WorkerId1",
                table: "ProjectWorkers");
        }
    }
}
