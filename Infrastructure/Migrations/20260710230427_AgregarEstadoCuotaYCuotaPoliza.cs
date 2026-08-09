using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AgregarEstadoCuotaYCuotaPoliza : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "EstadosCuota",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Nombre = table.Column<string>(type: "TEXT", nullable: false),
                    Descripcion = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EstadosCuota", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "CuotasPoliza",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    PolizaId = table.Column<int>(type: "INTEGER", nullable: false),
                    EstadoCuotaId = table.Column<int>(type: "INTEGER", nullable: false),
                    NroCuota = table.Column<int>(type: "INTEGER", nullable: false),
                    Monto = table.Column<decimal>(type: "TEXT", nullable: false),
                    FechaVencimiento = table.Column<DateTime>(type: "TEXT", nullable: false),
                    FechaPago = table.Column<DateTime>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CuotasPoliza", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CuotasPoliza_EstadosCuota_EstadoCuotaId",
                        column: x => x.EstadoCuotaId,
                        principalTable: "EstadosCuota",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_CuotasPoliza_Polizas_PolizaId",
                        column: x => x.PolizaId,
                        principalTable: "Polizas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "EstadosCuota",
                columns: new[] { "Id", "Descripcion", "Nombre" },
                values: new object[,]
                {
                    { 1, "Cuota aún no vencida ni pagada.", "Pendiente" },
                    { 2, "Cuota abonada por el cliente.", "Pagada" },
                    { 3, "Cuota impaga que superó su fecha de vencimiento.", "Vencida" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_CuotasPoliza_EstadoCuotaId",
                table: "CuotasPoliza",
                column: "EstadoCuotaId");

            migrationBuilder.CreateIndex(
                name: "IX_CuotasPoliza_PolizaId_NroCuota",
                table: "CuotasPoliza",
                columns: new[] { "PolizaId", "NroCuota" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CuotasPoliza");

            migrationBuilder.DropTable(
                name: "EstadosCuota");
        }
    }
}
