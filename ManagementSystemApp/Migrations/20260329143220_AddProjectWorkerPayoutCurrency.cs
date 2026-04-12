using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ManagementSystemApp.Migrations
{
    /// <inheritdoc />
    public partial class AddProjectWorkerPayoutCurrency : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "OneTimePayoutCurrency",
                table: "ProjectWorkers",
                type: "longtext",
                nullable: false)
                .Annotation("MySql:CharSet", "utf8mb4");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "OneTimePayoutCurrency",
                table: "ProjectWorkers");
        }
    }
}
