using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ParkingHub.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddParkingTenancy : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Parkings",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Slug = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    DominioCustom = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    Plan = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    AdminId = table.Column<string>(type: "character varying(450)", maxLength: 450, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<string>(type: "text", nullable: true),
                    UpdatedBy = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Parkings", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ConfiguracionesTurnos",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ParkingId = table.Column<Guid>(type: "uuid", nullable: false),
                    NumTurnos = table.Column<int>(type: "integer", nullable: false),
                    HorariosJson = table.Column<string>(type: "text", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<string>(type: "text", nullable: true),
                    UpdatedBy = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ConfiguracionesTurnos", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ConfiguracionesTurnos_Parkings_ParkingId",
                        column: x => x.ParkingId,
                        principalTable: "Parkings",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ModulosParking",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ParkingId = table.Column<Guid>(type: "uuid", nullable: false),
                    Modulo = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    Activo = table.Column<bool>(type: "boolean", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<string>(type: "text", nullable: true),
                    UpdatedBy = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ModulosParking", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ModulosParking_Parkings_ParkingId",
                        column: x => x.ParkingId,
                        principalTable: "Parkings",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUsers_ParkingId",
                table: "AspNetUsers",
                column: "ParkingId");

            migrationBuilder.CreateIndex(
                name: "IX_ConfiguracionesTurnos_ParkingId",
                table: "ConfiguracionesTurnos",
                column: "ParkingId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ModulosParking_ParkingId_Modulo",
                table: "ModulosParking",
                columns: new[] { "ParkingId", "Modulo" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Parkings_Slug",
                table: "Parkings",
                column: "Slug",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetUsers_Parkings_ParkingId",
                table: "AspNetUsers",
                column: "ParkingId",
                principalTable: "Parkings",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AspNetUsers_Parkings_ParkingId",
                table: "AspNetUsers");

            migrationBuilder.DropTable(
                name: "ConfiguracionesTurnos");

            migrationBuilder.DropTable(
                name: "ModulosParking");

            migrationBuilder.DropTable(
                name: "Parkings");

            migrationBuilder.DropIndex(
                name: "IX_AspNetUsers_ParkingId",
                table: "AspNetUsers");
        }
    }
}
