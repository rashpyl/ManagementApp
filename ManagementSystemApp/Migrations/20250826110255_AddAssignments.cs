using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ManagementSystemApp.Migrations
{
    /// <inheritdoc />
    public partial class AddAssignments : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AssignmentTasks_ProjectWorkers_ProjectWorkerId",
                table: "AssignmentTasks");

            migrationBuilder.DropPrimaryKey(
                name: "PK_AssignmentTasks",
                table: "AssignmentTasks");

            migrationBuilder.RenameTable(
                name: "AssignmentTasks",
                newName: "Assignments");

            migrationBuilder.RenameIndex(
                name: "IX_AssignmentTasks_ProjectWorkerId",
                table: "Assignments",
                newName: "IX_Assignments_ProjectWorkerId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Assignments",
                table: "Assignments",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Assignments_ProjectWorkers_ProjectWorkerId",
                table: "Assignments",
                column: "ProjectWorkerId",
                principalTable: "ProjectWorkers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Assignments_ProjectWorkers_ProjectWorkerId",
                table: "Assignments");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Assignments",
                table: "Assignments");

            migrationBuilder.RenameTable(
                name: "Assignments",
                newName: "AssignmentTasks");

            migrationBuilder.RenameIndex(
                name: "IX_Assignments_ProjectWorkerId",
                table: "AssignmentTasks",
                newName: "IX_AssignmentTasks_ProjectWorkerId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_AssignmentTasks",
                table: "AssignmentTasks",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_AssignmentTasks_ProjectWorkers_ProjectWorkerId",
                table: "AssignmentTasks",
                column: "ProjectWorkerId",
                principalTable: "ProjectWorkers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
