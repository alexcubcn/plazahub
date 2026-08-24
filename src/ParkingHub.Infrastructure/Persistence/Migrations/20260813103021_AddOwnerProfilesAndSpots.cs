using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ParkingHub.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddOwnerProfilesAndSpots : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PlazasParking_AspNetUsers_PropietarioId",
                table: "PlazasParking");

            // Drop and recreate because varchar→uuid cannot be cast automatically (dev only, no prod data)
            migrationBuilder.DropColumn(name: "PropietarioId", table: "PlazasParking");
            migrationBuilder.AddColumn<Guid>(
                name: "PropietarioId",
                table: "PlazasParking",
                type: "uuid",
                nullable: false,
                defaultValue: Guid.Empty);

            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                table: "PlazasParking",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Estado",
                table: "PlazasParking",
                type: "character varying(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<bool>(
                name: "FlexHabilitada",
                table: "PlazasParking",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "NumeroPlaza",
                table: "PlazasParking",
                type: "character varying(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "UpdatedBy",
                table: "PlazasParking",
                type: "text",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "AnunciosVenta",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    PlazaId = table.Column<Guid>(type: "uuid", nullable: false),
                    PrecioVenta = table.Column<decimal>(type: "numeric(12,2)", precision: 12, scale: 2, nullable: true),
                    VisibilidadPrecio = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    DescripcionVenta = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                    Estado = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AnunciosVenta", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AnunciosVenta_PlazasParking_PlazaId",
                        column: x => x.PlazaId,
                        principalTable: "PlazasParking",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "CaracteristicasPlaza",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    PlazaId = table.Column<Guid>(type: "uuid", nullable: false),
                    LargoCm = table.Column<int>(type: "integer", nullable: true),
                    AnchoCm = table.Column<int>(type: "integer", nullable: true),
                    AltoCm = table.Column<int>(type: "integer", nullable: true),
                    TiposVehiculoAceptados = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    TipoAcceso = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    Planta = table.Column<int>(type: "integer", nullable: true),
                    DescripcionAdicional = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    IndicacionesUbicacion = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    IndicacionesActualizadasPorId = table.Column<string>(type: "character varying(450)", maxLength: 450, nullable: true),
                    PlanoCoordenadasX = table.Column<decimal>(type: "numeric(5,2)", precision: 5, scale: 2, nullable: true),
                    PlanoCoordenadasY = table.Column<decimal>(type: "numeric(5,2)", precision: 5, scale: 2, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CaracteristicasPlaza", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CaracteristicasPlaza_PlazasParking_PlazaId",
                        column: x => x.PlazaId,
                        principalTable: "PlazasParking",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "FotosPlaza",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    PlazaId = table.Column<Guid>(type: "uuid", nullable: false),
                    Url = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: false),
                    Descripcion = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    Orden = table.Column<int>(type: "integer", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FotosPlaza", x => x.Id);
                    table.ForeignKey(
                        name: "FK_FotosPlaza_PlazasParking_PlazaId",
                        column: x => x.PlazaId,
                        principalTable: "PlazasParking",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PlanosParking",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ParkingId = table.Column<Guid>(type: "uuid", nullable: false),
                    Planta = table.Column<int>(type: "integer", nullable: false),
                    UrlImagen = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: false),
                    SubidoPorId = table.Column<string>(type: "character varying(450)", maxLength: 450, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PlanosParking", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Propietarios",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ParkingId = table.Column<Guid>(type: "uuid", nullable: false),
                    UserId = table.Column<string>(type: "character varying(450)", maxLength: 450, nullable: true),
                    NombreCompleto = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Nif = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    Telefono = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    Email = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false),
                    Iban = table.Column<string>(type: "character varying(34)", maxLength: 34, nullable: true),
                    Direccion = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    Notas = table.Column<string>(type: "text", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<string>(type: "text", nullable: true),
                    UpdatedBy = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Propietarios", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_PlazasParking_ParkingId_NumeroPlaza",
                table: "PlazasParking",
                columns: new[] { "ParkingId", "NumeroPlaza" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_AnunciosVenta_PlazaId_Activo",
                table: "AnunciosVenta",
                column: "PlazaId",
                unique: true,
                filter: "\"Estado\" = 'ACTIVO'");

            migrationBuilder.CreateIndex(
                name: "IX_CaracteristicasPlaza_PlazaId",
                table: "CaracteristicasPlaza",
                column: "PlazaId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_FotosPlaza_PlazaId_Orden",
                table: "FotosPlaza",
                columns: new[] { "PlazaId", "Orden" });

            migrationBuilder.CreateIndex(
                name: "IX_PlanosParking_ParkingId_Planta",
                table: "PlanosParking",
                columns: new[] { "ParkingId", "Planta" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Propietarios_ParkingId_Email",
                table: "Propietarios",
                columns: new[] { "ParkingId", "Email" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Propietarios_ParkingId_Nif",
                table: "Propietarios",
                columns: new[] { "ParkingId", "Nif" },
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_PlazasParking_Propietarios_PropietarioId",
                table: "PlazasParking",
                column: "PropietarioId",
                principalTable: "Propietarios",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PlazasParking_Propietarios_PropietarioId",
                table: "PlazasParking");

            migrationBuilder.DropTable(
                name: "AnunciosVenta");

            migrationBuilder.DropTable(
                name: "CaracteristicasPlaza");

            migrationBuilder.DropTable(
                name: "FotosPlaza");

            migrationBuilder.DropTable(
                name: "PlanosParking");

            migrationBuilder.DropTable(
                name: "Propietarios");

            migrationBuilder.DropIndex(
                name: "IX_PlazasParking_ParkingId_NumeroPlaza",
                table: "PlazasParking");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "PlazasParking");

            migrationBuilder.DropColumn(
                name: "Estado",
                table: "PlazasParking");

            migrationBuilder.DropColumn(
                name: "FlexHabilitada",
                table: "PlazasParking");

            migrationBuilder.DropColumn(
                name: "NumeroPlaza",
                table: "PlazasParking");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                table: "PlazasParking");

            migrationBuilder.AlterColumn<string>(
                name: "PropietarioId",
                table: "PlazasParking",
                type: "character varying(450)",
                maxLength: 450,
                nullable: false,
                oldClrType: typeof(Guid),
                oldType: "uuid");

            migrationBuilder.AddForeignKey(
                name: "FK_PlazasParking_AspNetUsers_PropietarioId",
                table: "PlazasParking",
                column: "PropietarioId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
