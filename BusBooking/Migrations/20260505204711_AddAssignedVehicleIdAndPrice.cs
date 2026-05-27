using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BusBooking.Migrations
{
    /// <inheritdoc />
    public partial class AddAssignedVehicleIdAndPrice : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CharterRequests_Buses_AssignedVehicleId",
                table: "CharterRequests");

            migrationBuilder.DropIndex(
                name: "IX_CharterRequests_AssignedVehicleId",
                table: "CharterRequests");

            migrationBuilder.AddColumn<int>(
                name: "AssignedBusId",
                table: "CharterRequests",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_CharterRequests_AssignedBusId",
                table: "CharterRequests",
                column: "AssignedBusId");

            migrationBuilder.AddForeignKey(
                name: "FK_CharterRequests_Buses_AssignedBusId",
                table: "CharterRequests",
                column: "AssignedBusId",
                principalTable: "Buses",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CharterRequests_Buses_AssignedBusId",
                table: "CharterRequests");

            migrationBuilder.DropIndex(
                name: "IX_CharterRequests_AssignedBusId",
                table: "CharterRequests");

            migrationBuilder.DropColumn(
                name: "AssignedBusId",
                table: "CharterRequests");

            migrationBuilder.CreateIndex(
                name: "IX_CharterRequests_AssignedVehicleId",
                table: "CharterRequests",
                column: "AssignedVehicleId");

            migrationBuilder.AddForeignKey(
                name: "FK_CharterRequests_Buses_AssignedVehicleId",
                table: "CharterRequests",
                column: "AssignedVehicleId",
                principalTable: "Buses",
                principalColumn: "Id");
        }
    }
}
