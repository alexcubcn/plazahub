using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ParkingHub.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddCommunityFinances : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ConceptosComunidad",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ParkingId = table.Column<Guid>(type: "uuid", nullable: false),
                    Titulo = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Descripcion = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    Tipo = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    Periodicidad = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    Importe = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    FechaInicio = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    FechaFin = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    Estado = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ConceptosComunidad", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ConceptosComunidad_Parkings_ParkingId",
                        column: x => x.ParkingId,
                        principalTable: "Parkings",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ConfiguracionComunidad",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ParkingId = table.Column<Guid>(type: "uuid", nullable: false),
                    DiasGraciaMoroso = table.Column<int>(type: "integer", nullable: false, defaultValue: 5),
                    IbanComunidad = table.Column<string>(type: "character varying(34)", maxLength: 34, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ConfiguracionComunidad", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ConfiguracionComunidad_Parkings_ParkingId",
                        column: x => x.ParkingId,
                        principalTable: "Parkings",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PagosComunidad",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ParkingId = table.Column<Guid>(type: "uuid", nullable: false),
                    ConceptoId = table.Column<Guid>(type: "uuid", nullable: false),
                    PropietarioId = table.Column<Guid>(type: "uuid", nullable: false),
                    Periodo = table.Column<string>(type: "character varying(7)", maxLength: 7, nullable: true),
                    Importe = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    Estado = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    FechaVencimiento = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    FechaPago = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PagosComunidad", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PagosComunidad_ConceptosComunidad_ConceptoId",
                        column: x => x.ConceptoId,
                        principalTable: "ConceptosComunidad",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PagosComunidad_Propietarios_PropietarioId",
                        column: x => x.PropietarioId,
                        principalTable: "Propietarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ConceptosComunidad_ParkingId",
                table: "ConceptosComunidad",
                column: "ParkingId");

            migrationBuilder.CreateIndex(
                name: "UX_ConfiguracionComunidad_ParkingId",
                table: "ConfiguracionComunidad",
                column: "ParkingId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PagosComunidad_ParkingId",
                table: "PagosComunidad",
                column: "ParkingId");

            migrationBuilder.CreateIndex(
                name: "IX_PagosComunidad_PropietarioId",
                table: "PagosComunidad",
                column: "PropietarioId");

            migrationBuilder.CreateIndex(
                name: "UX_PagosComunidad_Concepto_Propietario_Periodo",
                table: "PagosComunidad",
                columns: new[] { "ConceptoId", "PropietarioId", "Periodo" },
                unique: true,
                filter: "\"Periodo\" IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "UX_PagosComunidad_Concepto_Propietario_Sin_Periodo",
                table: "PagosComunidad",
                columns: new[] { "ConceptoId", "PropietarioId" },
                unique: true,
                filter: "\"Periodo\" IS NULL");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ConfiguracionComunidad");

            migrationBuilder.DropTable(
                name: "PagosComunidad");

            migrationBuilder.DropTable(
                name: "ConceptosComunidad");
        }
    }
}
