using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace YarganCore.Migrations
{
    /// <inheritdoc />
    public partial class GroundStationWithTleDatas3 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "TleData");

            migrationBuilder.AddColumn<string>(
                name: "TleDatas",
                table: "GroundStations",
                type: "jsonb",
                nullable: false,
                defaultValue: "{}");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "TleDatas",
                table: "GroundStations");

            migrationBuilder.CreateTable(
                name: "TleData",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    GroundStationId = table.Column<Guid>(type: "uuid", nullable: false),
                    GroundStationsId = table.Column<Guid>(type: "uuid", nullable: true),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false),
                    Line1 = table.Column<string>(type: "text", nullable: false),
                    Line2 = table.Column<string>(type: "text", nullable: false),
                    SatelliteName = table.Column<string>(type: "text", nullable: false),
                    UpdateDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TleData", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TleData_GroundStations_GroundStationsId",
                        column: x => x.GroundStationsId,
                        principalTable: "GroundStations",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_TleData_GroundStationsId",
                table: "TleData",
                column: "GroundStationsId");
        }
    }
}
