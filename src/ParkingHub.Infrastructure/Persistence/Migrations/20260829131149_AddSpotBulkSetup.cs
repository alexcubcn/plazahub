using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ParkingHub.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddSpotBulkSetup : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<Guid>(
                name: "PropietarioId",
                table: "PlazasParking",
                type: "uuid",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uuid");

            migrationBuilder.AddColumn<int>(
                name: "DigitosPlaza",
                table: "Parkings",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "PrefijoPlaza",
                table: "Parkings",
                type: "character varying(10)",
                maxLength: 10,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SeparadorPlaza",
                table: "Parkings",
                type: "character varying(2)",
                maxLength: 2,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DigitosPlaza",
                table: "Parkings");

            migrationBuilder.DropColumn(
                name: "PrefijoPlaza",
                table: "Parkings");

            migrationBuilder.DropColumn(
                name: "SeparadorPlaza",
                table: "Parkings");

            migrationBuilder.AlterColumn<Guid>(
                name: "PropietarioId",
                table: "PlazasParking",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uuid",
                oldNullable: true);
        }
    }
}
