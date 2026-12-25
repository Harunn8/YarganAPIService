using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace YarganCore.Migrations
{
    /// <inheritdoc />
    public partial class SyncDataInUseRelation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DataInUse_Devices_DevicesId",
                table: "DataInUse");

            migrationBuilder.DropIndex(
                name: "IX_DataInUse_DevicesId",
                table: "DataInUse");

            migrationBuilder.DropColumn(
                name: "DevicesId",
                table: "DataInUse");

            migrationBuilder.CreateIndex(
                name: "IX_DataInUse_DeviceId",
                table: "DataInUse",
                column: "DeviceId");

            migrationBuilder.AddForeignKey(
                name: "FK_DataInUse_Devices_DeviceId",
                table: "DataInUse",
                column: "DeviceId",
                principalTable: "Devices",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DataInUse_Devices_DeviceId",
                table: "DataInUse");

            migrationBuilder.DropIndex(
                name: "IX_DataInUse_DeviceId",
                table: "DataInUse");

            migrationBuilder.AddColumn<Guid>(
                name: "DevicesId",
                table: "DataInUse",
                type: "uuid",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_DataInUse_DevicesId",
                table: "DataInUse",
                column: "DevicesId");

            migrationBuilder.AddForeignKey(
                name: "FK_DataInUse_Devices_DevicesId",
                table: "DataInUse",
                column: "DevicesId",
                principalTable: "Devices",
                principalColumn: "Id");
        }
    }
}
