using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ParkingHub.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddRentalRequests : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "SolicitudesAlquiler",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ParkingId = table.Column<Guid>(type: "uuid", nullable: false),
                    PlazaId = table.Column<Guid>(type: "uuid", nullable: false),
                    Nombre = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Email = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false),
                    Telefono = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    Mensaje = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    Estado = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    InvitacionId = table.Column<Guid>(type: "uuid", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SolicitudesAlquiler", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SolicitudesAlquiler_InvitacionesRegistro_InvitacionId",
                        column: x => x.InvitacionId,
                        principalTable: "InvitacionesRegistro",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_SolicitudesAlquiler_Parkings_ParkingId",
                        column: x => x.ParkingId,
                        principalTable: "Parkings",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SolicitudesAlquiler_PlazasParking_PlazaId",
                        column: x => x.PlazaId,
                        principalTable: "PlazasParking",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_SolicitudesAlquiler_InvitacionId",
                table: "SolicitudesAlquiler",
                column: "InvitacionId");

            migrationBuilder.CreateIndex(
                name: "IX_SolicitudesAlquiler_ParkingId",
                table: "SolicitudesAlquiler",
                column: "ParkingId");

            migrationBuilder.CreateIndex(
                name: "IX_SolicitudesAlquiler_PlazaId_Estado",
                table: "SolicitudesAlquiler",
                columns: new[] { "PlazaId", "Estado" });

            migrationBuilder.CreateIndex(
                name: "UX_SolicitudesAlquiler_PlazaId_Aprobada",
                table: "SolicitudesAlquiler",
                column: "PlazaId",
                unique: true,
                filter: "\"Estado\" = 'APROBADA'");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SolicitudesAlquiler");
        }
    }
}
