using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ManagementSystemApp.Migrations
{
    /// <inheritdoc />
    public partial class AddSupervisorToWorker : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Supervisor",
                table: "Workers");

            migrationBuilder.AddColumn<int>(
                name: "SupervisorId",
                table: "Workers",
                type: "int",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "Workers",
                keyColumn: "Id",
                keyValue: 1,
                column: "SupervisorId",
                value: null);

            migrationBuilder.UpdateData(
                table: "Workers",
                keyColumn: "Id",
                keyValue: 2,
                column: "SupervisorId",
                value: null);

            migrationBuilder.UpdateData(
                table: "Workers",
                keyColumn: "Id",
                keyValue: 3,
                column: "SupervisorId",
                value: null);

            migrationBuilder.CreateIndex(
                name: "IX_Workers_SupervisorId",
                table: "Workers",
                column: "SupervisorId");

            migrationBuilder.AddForeignKey(
                name: "FK_Workers_Workers_SupervisorId",
                table: "Workers",
                column: "SupervisorId",
                principalTable: "Workers",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Workers_Workers_SupervisorId",
                table: "Workers");

            migrationBuilder.DropIndex(
                name: "IX_Workers_SupervisorId",
                table: "Workers");

            migrationBuilder.DropColumn(
                name: "SupervisorId",
                table: "Workers");

            migrationBuilder.AddColumn<string>(
                name: "Supervisor",
                table: "Workers",
                type: "varchar(100)",
                maxLength: 100,
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.UpdateData(
                table: "Workers",
                keyColumn: "Id",
                keyValue: 1,
                column: "Supervisor",
                value: null);

            migrationBuilder.UpdateData(
                table: "Workers",
                keyColumn: "Id",
                keyValue: 2,
                column: "Supervisor",
                value: null);

            migrationBuilder.UpdateData(
                table: "Workers",
                keyColumn: "Id",
                keyValue: 3,
                column: "Supervisor",
                value: null);
        }
    }
}
