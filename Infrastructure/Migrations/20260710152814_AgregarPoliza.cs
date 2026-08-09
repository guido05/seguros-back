using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AgregarPoliza : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Polizas",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    ClienteId = table.Column<int>(type: "INTEGER", nullable: false),
                    VehiculoId = table.Column<int>(type: "INTEGER", nullable: false),
                    AseguradoraId = table.Column<int>(type: "INTEGER", nullable: false),
                    TipoPolizaId = table.Column<int>(type: "INTEGER", nullable: false),
                    TipoCoberturaId = table.Column<int>(type: "INTEGER", nullable: false),
                    EstadoPolizaId = table.Column<int>(type: "INTEGER", nullable: false),
                    NroPoliza = table.Column<string>(type: "TEXT", nullable: false),
                    Prima = table.Column<decimal>(type: "TEXT", nullable: false),
                    SumaAsegurada = table.Column<decimal>(type: "TEXT", nullable: false),
                    Franquicia = table.Column<decimal>(type: "TEXT", nullable: true),
                    ComisionAgente = table.Column<decimal>(type: "TEXT", nullable: true),
                    VigenciaDesde = table.Column<DateTime>(type: "TEXT", nullable: false),
                    VigenciaHasta = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Polizas", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Polizas_Aseguradoras_AseguradoraId",
                        column: x => x.AseguradoraId,
                        principalTable: "Aseguradoras",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Polizas_Clientes_ClienteId",
                        column: x => x.ClienteId,
                        principalTable: "Clientes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Polizas_EstadosPoliza_EstadoPolizaId",
                        column: x => x.EstadoPolizaId,
                        principalTable: "EstadosPoliza",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Polizas_TiposCobertura_TipoCoberturaId",
                        column: x => x.TipoCoberturaId,
                        principalTable: "TiposCobertura",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Polizas_TiposPoliza_TipoPolizaId",
                        column: x => x.TipoPolizaId,
                        principalTable: "TiposPoliza",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Polizas_Vehiculos_VehiculoId",
                        column: x => x.VehiculoId,
                        principalTable: "Vehiculos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Polizas_AseguradoraId",
                table: "Polizas",
                column: "AseguradoraId");

            migrationBuilder.CreateIndex(
                name: "IX_Polizas_ClienteId",
                table: "Polizas",
                column: "ClienteId");

            migrationBuilder.CreateIndex(
                name: "IX_Polizas_EstadoPolizaId",
                table: "Polizas",
                column: "EstadoPolizaId");

            migrationBuilder.CreateIndex(
                name: "IX_Polizas_NroPoliza",
                table: "Polizas",
                column: "NroPoliza",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Polizas_TipoCoberturaId",
                table: "Polizas",
                column: "TipoCoberturaId");

            migrationBuilder.CreateIndex(
                name: "IX_Polizas_TipoPolizaId",
                table: "Polizas",
                column: "TipoPolizaId");

            migrationBuilder.CreateIndex(
                name: "IX_Polizas_VehiculoId",
                table: "Polizas",
                column: "VehiculoId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Polizas");
        }
    }
}
