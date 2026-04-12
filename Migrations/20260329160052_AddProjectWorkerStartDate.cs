using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ManagementSystemApp.Migrations
{
    /// <inheritdoc />
    public partial class AddProjectWorkerStartDate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "StartDate",
                table: "ProjectWorkers",
                type: "datetime(6)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "StartDate",
                table: "ProjectWorkers");
        }
    }
}
