using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ParkingHub.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddCommunityIncidents : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "incidencias",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ParkingId = table.Column<Guid>(type: "uuid", nullable: false),
                    Titulo = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Descripcion = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: false),
                    Categoria = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    Urgencia = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    Estado = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    AutorId = table.Column<string>(type: "character varying(450)", maxLength: 450, nullable: false),
                    AsignadaAId = table.Column<string>(type: "character varying(450)", maxLength: 450, nullable: true),
                    CreadaEn = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_incidencias", x => x.Id);
                    table.ForeignKey(
                        name: "FK_incidencias_Parkings_ParkingId",
                        column: x => x.ParkingId,
                        principalTable: "Parkings",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "sugerencias_quejas",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ParkingId = table.Column<Guid>(type: "uuid", nullable: false),
                    Tipo = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    Contenido = table.Column<string>(type: "character varying(3000)", maxLength: 3000, nullable: false),
                    AutorId = table.Column<string>(type: "character varying(450)", maxLength: 450, nullable: true),
                    Anonima = table.Column<bool>(type: "boolean", nullable: false),
                    Estado = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    NotaRespuesta = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                    CreadaEn = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_sugerencias_quejas", x => x.Id);
                    table.ForeignKey(
                        name: "FK_sugerencias_quejas_Parkings_ParkingId",
                        column: x => x.ParkingId,
                        principalTable: "Parkings",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "adjuntos_incidencia",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    IncidenciaId = table.Column<Guid>(type: "uuid", nullable: false),
                    RutaFichero = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    NombreFicheroOriginal = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    TamanioBytes = table.Column<long>(type: "bigint", nullable: false),
                    SubidoEn = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_adjuntos_incidencia", x => x.Id);
                    table.ForeignKey(
                        name: "FK_adjuntos_incidencia_incidencias_IncidenciaId",
                        column: x => x.IncidenciaId,
                        principalTable: "incidencias",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "comentarios_incidencia",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    IncidenciaId = table.Column<Guid>(type: "uuid", nullable: false),
                    AutorId = table.Column<string>(type: "character varying(450)", maxLength: 450, nullable: false),
                    Texto = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: false),
                    CreadoEn = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_comentarios_incidencia", x => x.Id);
                    table.ForeignKey(
                        name: "FK_comentarios_incidencia_incidencias_IncidenciaId",
                        column: x => x.IncidenciaId,
                        principalTable: "incidencias",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_adjuntos_incidencia_IncidenciaId",
                table: "adjuntos_incidencia",
                column: "IncidenciaId");

            migrationBuilder.CreateIndex(
                name: "IX_comentarios_incidencia_IncidenciaId",
                table: "comentarios_incidencia",
                column: "IncidenciaId");

            migrationBuilder.CreateIndex(
                name: "IX_incidencias_ParkingId",
                table: "incidencias",
                column: "ParkingId");

            migrationBuilder.CreateIndex(
                name: "IX_incidencias_ParkingId_Estado",
                table: "incidencias",
                columns: new[] { "ParkingId", "Estado" });

            migrationBuilder.CreateIndex(
                name: "IX_sugerencias_quejas_ParkingId",
                table: "sugerencias_quejas",
                column: "ParkingId");

            migrationBuilder.CreateIndex(
                name: "IX_sugerencias_quejas_ParkingId_Estado",
                table: "sugerencias_quejas",
                columns: new[] { "ParkingId", "Estado" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "adjuntos_incidencia");

            migrationBuilder.DropTable(
                name: "comentarios_incidencia");

            migrationBuilder.DropTable(
                name: "sugerencias_quejas");

            migrationBuilder.DropTable(
                name: "incidencias");
        }
    }
}
