using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AgregarSiniestro : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "EstadosSiniestro",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Nombre = table.Column<string>(type: "TEXT", nullable: false),
                    Descripcion = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EstadosSiniestro", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TiposSiniestro",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Nombre = table.Column<string>(type: "TEXT", nullable: false),
                    Descripcion = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TiposSiniestro", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Siniestros",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    PolizaId = table.Column<int>(type: "INTEGER", nullable: false),
                    TipoSiniestroId = table.Column<int>(type: "INTEGER", nullable: false),
                    EstadoSiniestroId = table.Column<int>(type: "INTEGER", nullable: false),
                    Descripcion = table.Column<string>(type: "TEXT", nullable: false),
                    FechaDenuncia = table.Column<DateTime>(type: "TEXT", nullable: false),
                    NroExpediente = table.Column<string>(type: "TEXT", nullable: true),
                    MontoLiquidado = table.Column<decimal>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Siniestros", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Siniestros_EstadosSiniestro_EstadoSiniestroId",
                        column: x => x.EstadoSiniestroId,
                        principalTable: "EstadosSiniestro",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Siniestros_Polizas_PolizaId",
                        column: x => x.PolizaId,
                        principalTable: "Polizas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Siniestros_TiposSiniestro_TipoSiniestroId",
                        column: x => x.TipoSiniestroId,
                        principalTable: "TiposSiniestro",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "EstadosSiniestro",
                columns: new[] { "Id", "Descripcion", "Nombre" },
                values: new object[,]
                {
                    { 1, "Siniestro recién denunciado.", "Iniciado" },
                    { 2, "Siniestro en trámite ante la aseguradora.", "En proceso" },
                    { 3, "Siniestro resuelto con pago liquidado.", "Liquidado" },
                    { 4, "Siniestro rechazado por la aseguradora.", "Rechazado" }
                });

            migrationBuilder.InsertData(
                table: "TiposSiniestro",
                columns: new[] { "Id", "Descripcion", "Nombre" },
                values: new object[,]
                {
                    { 1, "Colisión con otro vehículo u objeto.", "Choque" },
                    { 2, "Sustracción total del vehículo.", "Robo" },
                    { 3, "Daño en parabrisas, lunetas o ventanillas.", "Rotura de cristales" },
                    { 4, "Daño total o parcial por fuego.", "Incendio" },
                    { 5, "Daño por caída de granizo.", "Granizo" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Siniestros_EstadoSiniestroId",
                table: "Siniestros",
                column: "EstadoSiniestroId");

            migrationBuilder.CreateIndex(
                name: "IX_Siniestros_NroExpediente",
                table: "Siniestros",
                column: "NroExpediente",
                unique: true,
                filter: "NroExpediente IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Siniestros_PolizaId",
                table: "Siniestros",
                column: "PolizaId");

            migrationBuilder.CreateIndex(
                name: "IX_Siniestros_TipoSiniestroId",
                table: "Siniestros",
                column: "TipoSiniestroId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Siniestros");

            migrationBuilder.DropTable(
                name: "EstadosSiniestro");

            migrationBuilder.DropTable(
                name: "TiposSiniestro");
        }
    }
}
