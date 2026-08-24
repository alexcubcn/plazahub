using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ParkingHub.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddCommunityCommsAndDirectory : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "comunicados",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ParkingId = table.Column<Guid>(type: "uuid", nullable: false),
                    Titulo = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Cuerpo = table.Column<string>(type: "text", nullable: false),
                    Tipo = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    Destinatarios = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    AutorId = table.Column<string>(type: "character varying(450)", maxLength: 450, nullable: false),
                    PublicadoEn = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_comunicados", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "directorio_contactos",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ParkingId = table.Column<Guid>(type: "uuid", nullable: false),
                    Nombre = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Telefono = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    Categoria = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    Descripcion = table.Column<string>(type: "text", nullable: true),
                    Email = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    Orden = table.Column<int>(type: "integer", nullable: false),
                    Activo = table.Column<bool>(type: "boolean", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_directorio_contactos", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "documentos_comunidad",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ParkingId = table.Column<Guid>(type: "uuid", nullable: false),
                    Nombre = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Tipo = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    Descripcion = table.Column<string>(type: "text", nullable: true),
                    VersionVigenteId = table.Column<Guid>(type: "uuid", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_documentos_comunidad", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "reuniones",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ParkingId = table.Column<Guid>(type: "uuid", nullable: false),
                    Titulo = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Descripcion = table.Column<string>(type: "text", nullable: true),
                    FechaHora = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Lugar = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: false),
                    Modalidad = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    Estado = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    Acta = table.Column<string>(type: "text", nullable: true),
                    CreadaPorId = table.Column<string>(type: "character varying(450)", maxLength: 450, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_reuniones", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "lecturas_comunicado",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ComunicadoId = table.Column<Guid>(type: "uuid", nullable: false),
                    UserId = table.Column<string>(type: "character varying(450)", maxLength: 450, nullable: false),
                    FechaLectura = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_lecturas_comunicado", x => x.Id);
                    table.ForeignKey(
                        name: "FK_lecturas_comunicado_comunicados_ComunicadoId",
                        column: x => x.ComunicadoId,
                        principalTable: "comunicados",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "versiones_documento",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    DocumentoId = table.Column<Guid>(type: "uuid", nullable: false),
                    NumeroVersion = table.Column<int>(type: "integer", nullable: false),
                    RutaFichero = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    NombreFicheroOriginal = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    TamanioBytes = table.Column<long>(type: "bigint", nullable: false),
                    SubidoPorId = table.Column<string>(type: "character varying(450)", maxLength: 450, nullable: false),
                    SubidoEn = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_versiones_documento", x => x.Id);
                    table.ForeignKey(
                        name: "FK_versiones_documento_documentos_comunidad_DocumentoId",
                        column: x => x.DocumentoId,
                        principalTable: "documentos_comunidad",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "asistencias_reunion",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ReunionId = table.Column<Guid>(type: "uuid", nullable: false),
                    PropietarioUserId = table.Column<string>(type: "character varying(450)", maxLength: 450, nullable: false),
                    Estado = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_asistencias_reunion", x => x.Id);
                    table.ForeignKey(
                        name: "FK_asistencias_reunion_reuniones_ReunionId",
                        column: x => x.ReunionId,
                        principalTable: "reuniones",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_asistencias_reunion_ReunionId_PropietarioUserId",
                table: "asistencias_reunion",
                columns: new[] { "ReunionId", "PropietarioUserId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_comunicados_ParkingId",
                table: "comunicados",
                column: "ParkingId");

            migrationBuilder.CreateIndex(
                name: "IX_directorio_contactos_ParkingId_Orden",
                table: "directorio_contactos",
                columns: new[] { "ParkingId", "Orden" });

            migrationBuilder.CreateIndex(
                name: "IX_documentos_comunidad_ParkingId",
                table: "documentos_comunidad",
                column: "ParkingId");

            migrationBuilder.CreateIndex(
                name: "IX_lecturas_comunicado_ComunicadoId_UserId",
                table: "lecturas_comunicado",
                columns: new[] { "ComunicadoId", "UserId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_reuniones_ParkingId",
                table: "reuniones",
                column: "ParkingId");

            migrationBuilder.CreateIndex(
                name: "IX_versiones_documento_DocumentoId_NumeroVersion",
                table: "versiones_documento",
                columns: new[] { "DocumentoId", "NumeroVersion" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "asistencias_reunion");

            migrationBuilder.DropTable(
                name: "directorio_contactos");

            migrationBuilder.DropTable(
                name: "lecturas_comunicado");

            migrationBuilder.DropTable(
                name: "versiones_documento");

            migrationBuilder.DropTable(
                name: "reuniones");

            migrationBuilder.DropTable(
                name: "comunicados");

            migrationBuilder.DropTable(
                name: "documentos_comunidad");
        }
    }
}
