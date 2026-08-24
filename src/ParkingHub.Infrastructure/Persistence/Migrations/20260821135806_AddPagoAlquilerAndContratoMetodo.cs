using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ParkingHub.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddPagoAlquilerAndContratoMetodo : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "MetodoPagoConfigurado",
                table: "ContratosAlquiler",
                type: "character varying(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "EFECTIVO");

            migrationBuilder.CreateTable(
                name: "PagosAlquiler",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ParkingId = table.Column<Guid>(type: "uuid", nullable: false),
                    ContratoId = table.Column<Guid>(type: "uuid", nullable: false),
                    InquilinoId = table.Column<string>(type: "character varying(450)", maxLength: 450, nullable: false),
                    Periodo = table.Column<string>(type: "character varying(7)", maxLength: 7, nullable: false),
                    Monto = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    Metodo = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    Estado = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    FechaPago = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    StripePaymentId = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    Notas = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PagosAlquiler", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PagosAlquiler_ContratosAlquiler_ContratoId",
                        column: x => x.ContratoId,
                        principalTable: "ContratosAlquiler",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_PagosAlquiler_ParkingId",
                table: "PagosAlquiler",
                column: "ParkingId");

            migrationBuilder.CreateIndex(
                name: "UX_PagosAlquiler_Contrato_Periodo",
                table: "PagosAlquiler",
                columns: new[] { "ContratoId", "Periodo" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PagosAlquiler");

            migrationBuilder.DropColumn(
                name: "MetodoPagoConfigurado",
                table: "ContratosAlquiler");
        }
    }
}
