using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ParkingHub.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddGaritaCalendar : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "MaxDiasAntelacion",
                table: "ConfiguracionesTurnos",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "MaxDiasAntelacionActualizadoEn",
                table: "ConfiguracionesTurnos",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MaxDiasAntelacionActualizadoPorId",
                table: "ConfiguracionesTurnos",
                type: "text",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "dias_garita",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ParkingId = table.Column<Guid>(type: "uuid", nullable: false),
                    Fecha = table.Column<DateOnly>(type: "date", nullable: false),
                    CreadoPorId = table.Column<string>(type: "character varying(450)", maxLength: 450, nullable: false),
                    CreadoEn = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_dias_garita", x => x.Id);
                    table.ForeignKey(
                        name: "FK_dias_garita_Parkings_ParkingId",
                        column: x => x.ParkingId,
                        principalTable: "Parkings",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "franjas_garita",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    DiaGaritaId = table.Column<Guid>(type: "uuid", nullable: false),
                    HoraInicio = table.Column<TimeOnly>(type: "time without time zone", nullable: false),
                    HoraFin = table.Column<TimeOnly>(type: "time without time zone", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_franjas_garita", x => x.Id);
                    table.ForeignKey(
                        name: "FK_franjas_garita_dias_garita_DiaGaritaId",
                        column: x => x.DiaGaritaId,
                        principalTable: "dias_garita",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "visitas_garita",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ParkingId = table.Column<Guid>(type: "uuid", nullable: false),
                    FranjaGaritaId = table.Column<Guid>(type: "uuid", nullable: false),
                    InquilinoId = table.Column<string>(type: "character varying(450)", maxLength: 450, nullable: false),
                    Estado = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    Nota = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    PagoAlquilerId = table.Column<Guid>(type: "uuid", nullable: true),
                    CreadaEn = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_visitas_garita", x => x.Id);
                    table.ForeignKey(
                        name: "FK_visitas_garita_Parkings_ParkingId",
                        column: x => x.ParkingId,
                        principalTable: "Parkings",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_visitas_garita_franjas_garita_FranjaGaritaId",
                        column: x => x.FranjaGaritaId,
                        principalTable: "franjas_garita",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_dias_garita_ParkingId",
                table: "dias_garita",
                column: "ParkingId");

            migrationBuilder.CreateIndex(
                name: "IX_dias_garita_ParkingId_Fecha",
                table: "dias_garita",
                columns: new[] { "ParkingId", "Fecha" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_franjas_garita_DiaGaritaId",
                table: "franjas_garita",
                column: "DiaGaritaId");

            migrationBuilder.CreateIndex(
                name: "IX_visitas_garita_FranjaGaritaId_InquilinoId",
                table: "visitas_garita",
                columns: new[] { "FranjaGaritaId", "InquilinoId" });

            migrationBuilder.CreateIndex(
                name: "IX_visitas_garita_ParkingId_Estado",
                table: "visitas_garita",
                columns: new[] { "ParkingId", "Estado" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "visitas_garita");

            migrationBuilder.DropTable(
                name: "franjas_garita");

            migrationBuilder.DropTable(
                name: "dias_garita");

            migrationBuilder.DropColumn(
                name: "MaxDiasAntelacion",
                table: "ConfiguracionesTurnos");

            migrationBuilder.DropColumn(
                name: "MaxDiasAntelacionActualizadoEn",
                table: "ConfiguracionesTurnos");

            migrationBuilder.DropColumn(
                name: "MaxDiasAntelacionActualizadoPorId",
                table: "ConfiguracionesTurnos");
        }
    }
}
