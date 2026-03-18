using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Backend.Migrations
{
    /// <inheritdoc />
    public partial class AddStationMonitor : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "status",
                table: "StationStatus",
                newName: "StatusName");

            migrationBuilder.AddColumn<bool>(
                name: "IsOnline",
                table: "StationStatus",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "LastSeen",
                table: "StationStatus",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsOnline",
                table: "StationStatus");

            migrationBuilder.DropColumn(
                name: "LastSeen",
                table: "StationStatus");

            migrationBuilder.RenameColumn(
                name: "StatusName",
                table: "StationStatus",
                newName: "status");
        }
    }
}
