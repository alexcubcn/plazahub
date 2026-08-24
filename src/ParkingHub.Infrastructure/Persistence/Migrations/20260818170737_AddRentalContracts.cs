using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ParkingHub.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddRentalContracts : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ContratosAlquiler",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ParkingId = table.Column<Guid>(type: "uuid", nullable: false),
                    PlazaId = table.Column<Guid>(type: "uuid", nullable: false),
                    InquilinoId = table.Column<string>(type: "character varying(450)", maxLength: 450, nullable: false),
                    SolicitudId = table.Column<Guid>(type: "uuid", nullable: true),
                    FechaInicio = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    FechaFin = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    PrecioMensual = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    Estado = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    NotasInternas = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ContratosAlquiler", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ContratosAlquiler_Parkings_ParkingId",
                        column: x => x.ParkingId,
                        principalTable: "Parkings",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ContratosAlquiler_PlazasParking_PlazaId",
                        column: x => x.PlazaId,
                        principalTable: "PlazasParking",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ContratosAlquiler_SolicitudesAlquiler_SolicitudId",
                        column: x => x.SolicitudId,
                        principalTable: "SolicitudesAlquiler",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ContratosAlquiler_ParkingId",
                table: "ContratosAlquiler",
                column: "ParkingId");

            migrationBuilder.CreateIndex(
                name: "IX_ContratosAlquiler_PlazaId_Estado",
                table: "ContratosAlquiler",
                columns: new[] { "PlazaId", "Estado" });

            migrationBuilder.CreateIndex(
                name: "IX_ContratosAlquiler_SolicitudId",
                table: "ContratosAlquiler",
                column: "SolicitudId");

            migrationBuilder.CreateIndex(
                name: "UX_ContratosAlquiler_PlazaId_Activo",
                table: "ContratosAlquiler",
                column: "PlazaId",
                unique: true,
                filter: "\"Estado\" = 'ACTIVO'");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ContratosAlquiler");
        }
    }
}
