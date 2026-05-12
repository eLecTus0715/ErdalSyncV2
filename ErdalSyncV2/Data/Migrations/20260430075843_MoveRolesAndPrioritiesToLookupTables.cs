using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ErdalSyncV2.Data.Migrations
{
    /// <inheritdoc />
    public partial class MoveRolesAndPrioritiesToLookupTables : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Priority",
                table: "Tickets",
                newName: "PriorityId");

            migrationBuilder.RenameColumn(
                name: "ProjectRole",
                table: "ProjectMemberships",
                newName: "ProjectRoleId");

            migrationBuilder.CreateIndex(
                name: "IX_Tickets_PriorityId",
                table: "Tickets",
                column: "PriorityId");

            migrationBuilder.CreateIndex(
                name: "IX_ProjectMemberships_ProjectRoleId",
                table: "ProjectMemberships",
                column: "ProjectRoleId");

            migrationBuilder.AddForeignKey(
                name: "FK_ProjectMemberships_ProjectRoles_ProjectRoleId",
                table: "ProjectMemberships",
                column: "ProjectRoleId",
                principalTable: "ProjectRoles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Tickets_TicketPriorities_PriorityId",
                table: "Tickets",
                column: "PriorityId",
                principalTable: "TicketPriorities",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ProjectMemberships_ProjectRoles_ProjectRoleId",
                table: "ProjectMemberships");

            migrationBuilder.DropForeignKey(
                name: "FK_Tickets_TicketPriorities_PriorityId",
                table: "Tickets");

            migrationBuilder.DropIndex(
                name: "IX_Tickets_PriorityId",
                table: "Tickets");

            migrationBuilder.DropIndex(
                name: "IX_ProjectMemberships_ProjectRoleId",
                table: "ProjectMemberships");

            migrationBuilder.RenameColumn(
                name: "PriorityId",
                table: "Tickets",
                newName: "Priority");

            migrationBuilder.RenameColumn(
                name: "ProjectRoleId",
                table: "ProjectMemberships",
                newName: "ProjectRole");
        }
    }
}
