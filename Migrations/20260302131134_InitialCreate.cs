using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Backend.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Timestamp",
                table: "ErrorLogs");

            migrationBuilder.RenameColumn(
                name: "ErrorName",
                table: "ErrorLogs",
                newName: "ErrorDescription");

            migrationBuilder.RenameColumn(
                name: "CreatedAt",
                table: "ErrorLogs",
                newName: "StartTime");

            migrationBuilder.RenameColumn(
                name: "ErrorMessage",
                table: "DigitalSignals",
                newName: "ErrorDescription");

            migrationBuilder.AddColumn<DateTime>(
                name: "EndTime",
                table: "ErrorLogs",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "ErrorCode",
                table: "ErrorLogs",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ErrorLevel",
                table: "ErrorLogs",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "ProcessStatus",
                table: "ErrorLogs",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "ErrorLevel",
                table: "DigitalSignals",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "ErrorSystem",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Station = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Device = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ErrorName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Timestamp = table.Column<long>(type: "bigint", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ErrorSystem", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ErrorSystem");

            migrationBuilder.DropColumn(
                name: "EndTime",
                table: "ErrorLogs");

            migrationBuilder.DropColumn(
                name: "ErrorCode",
                table: "ErrorLogs");

            migrationBuilder.DropColumn(
                name: "ErrorLevel",
                table: "ErrorLogs");

            migrationBuilder.DropColumn(
                name: "ProcessStatus",
                table: "ErrorLogs");

            migrationBuilder.DropColumn(
                name: "ErrorLevel",
                table: "DigitalSignals");

            migrationBuilder.RenameColumn(
                name: "StartTime",
                table: "ErrorLogs",
                newName: "CreatedAt");

            migrationBuilder.RenameColumn(
                name: "ErrorDescription",
                table: "ErrorLogs",
                newName: "ErrorName");

            migrationBuilder.RenameColumn(
                name: "ErrorDescription",
                table: "DigitalSignals",
                newName: "ErrorMessage");

            migrationBuilder.AddColumn<long>(
                name: "Timestamp",
                table: "ErrorLogs",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);
        }
    }
}
