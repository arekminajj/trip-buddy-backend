using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace tripbuddy.Migrations
{
    /// <inheritdoc />
    public partial class ChangeLocationToString : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AspNetUsers_Trip_TripId",
                table: "AspNetUsers");

            migrationBuilder.DropForeignKey(
                name: "FK_Trip_AspNetUsers_OwnerId",
                table: "Trip");

            migrationBuilder.DropForeignKey(
                name: "FK_Trip_Location_EndLocationId",
                table: "Trip");

            migrationBuilder.DropForeignKey(
                name: "FK_Trip_Location_StartLocationId",
                table: "Trip");

            migrationBuilder.DropIndex(
                name: "IX_AspNetUsers_TripId",
                table: "AspNetUsers");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Trip",
                table: "Trip");

            migrationBuilder.DropIndex(
                name: "IX_Trip_EndLocationId",
                table: "Trip");

            migrationBuilder.DropIndex(
                name: "IX_Trip_StartLocationId",
                table: "Trip");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Location",
                table: "Location");

            migrationBuilder.DropColumn(
                name: "TripId",
                table: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "EndLocationId",
                table: "Trip");

            migrationBuilder.DropColumn(
                name: "StartLocationId",
                table: "Trip");

            migrationBuilder.RenameTable(
                name: "Trip",
                newName: "Trips");

            migrationBuilder.RenameTable(
                name: "Location",
                newName: "Locations");

            migrationBuilder.RenameIndex(
                name: "IX_Trip_OwnerId",
                table: "Trips",
                newName: "IX_Trips_OwnerId");

            migrationBuilder.AddColumn<string>(
                name: "EndLocation",
                table: "Trips",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "StartLocation",
                table: "Trips",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Trips",
                table: "Trips",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Locations",
                table: "Locations",
                column: "Id");

            migrationBuilder.CreateTable(
                name: "TripUser",
                columns: table => new
                {
                    MembersId = table.Column<string>(type: "text", nullable: false),
                    TripId = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TripUser", x => new { x.MembersId, x.TripId });
                    table.ForeignKey(
                        name: "FK_TripUser_AspNetUsers_MembersId",
                        column: x => x.MembersId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_TripUser_Trips_TripId",
                        column: x => x.TripId,
                        principalTable: "Trips",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_TripUser_TripId",
                table: "TripUser",
                column: "TripId");

            migrationBuilder.AddForeignKey(
                name: "FK_Trips_AspNetUsers_OwnerId",
                table: "Trips",
                column: "OwnerId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Trips_AspNetUsers_OwnerId",
                table: "Trips");

            migrationBuilder.DropTable(
                name: "TripUser");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Trips",
                table: "Trips");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Locations",
                table: "Locations");

            migrationBuilder.DropColumn(
                name: "EndLocation",
                table: "Trips");

            migrationBuilder.DropColumn(
                name: "StartLocation",
                table: "Trips");

            migrationBuilder.RenameTable(
                name: "Trips",
                newName: "Trip");

            migrationBuilder.RenameTable(
                name: "Locations",
                newName: "Location");

            migrationBuilder.RenameIndex(
                name: "IX_Trips_OwnerId",
                table: "Trip",
                newName: "IX_Trip_OwnerId");

            migrationBuilder.AddColumn<int>(
                name: "TripId",
                table: "AspNetUsers",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "EndLocationId",
                table: "Trip",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "StartLocationId",
                table: "Trip",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddPrimaryKey(
                name: "PK_Trip",
                table: "Trip",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Location",
                table: "Location",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUsers_TripId",
                table: "AspNetUsers",
                column: "TripId");

            migrationBuilder.CreateIndex(
                name: "IX_Trip_EndLocationId",
                table: "Trip",
                column: "EndLocationId");

            migrationBuilder.CreateIndex(
                name: "IX_Trip_StartLocationId",
                table: "Trip",
                column: "StartLocationId");

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetUsers_Trip_TripId",
                table: "AspNetUsers",
                column: "TripId",
                principalTable: "Trip",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Trip_AspNetUsers_OwnerId",
                table: "Trip",
                column: "OwnerId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Trip_Location_EndLocationId",
                table: "Trip",
                column: "EndLocationId",
                principalTable: "Location",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Trip_Location_StartLocationId",
                table: "Trip",
                column: "StartLocationId",
                principalTable: "Location",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
