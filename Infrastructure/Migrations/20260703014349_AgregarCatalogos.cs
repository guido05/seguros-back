using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AgregarCatalogos : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "EstadosPoliza",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Nombre = table.Column<string>(type: "TEXT", nullable: false),
                    Descripcion = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EstadosPoliza", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TiposCobertura",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Nombre = table.Column<string>(type: "TEXT", nullable: false),
                    Descripcion = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TiposCobertura", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TiposPoliza",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Nombre = table.Column<string>(type: "TEXT", nullable: false),
                    Descripcion = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TiposPoliza", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TiposVehiculo",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Nombre = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TiposVehiculo", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TiposSeguro",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    TipoVehiculoId = table.Column<int>(type: "INTEGER", nullable: false),
                    TipoCoberturaId = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TiposSeguro", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TiposSeguro_TiposCobertura_TipoCoberturaId",
                        column: x => x.TipoCoberturaId,
                        principalTable: "TiposCobertura",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_TiposSeguro_TiposVehiculo_TipoVehiculoId",
                        column: x => x.TipoVehiculoId,
                        principalTable: "TiposVehiculo",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "EstadosPoliza",
                columns: new[] { "Id", "Descripcion", "Nombre" },
                values: new object[,]
                {
                    { 1, "Póliza activa y al día.", "Vigente" },
                    { 2, "Vence en los próximos 30 días.", "Por Vencer" },
                    { 3, "Expiró sin renovar.", "Vencida" },
                    { 4, "Suspendida por deuda en cuotas.", "Suspendida" },
                    { 5, "Dada de baja definitiva.", "Cancelada" },
                    { 6, "En proceso de renovación.", "En Renovación" }
                });

            migrationBuilder.InsertData(
                table: "TiposCobertura",
                columns: new[] { "Id", "Descripcion", "Nombre" },
                values: new object[,]
                {
                    { 1, "Cubre daños a terceros. Obligatorio por ley.", "Responsabilidad Civil" },
                    { 2, "RC + robo e incendio total.", "Terceros Completo" },
                    { 3, "RC + robo e incendio total/parcial + cristales.", "Terceros Completo Plus" },
                    { 4, "Cobertura total incluyendo daños propios.", "Todo Riesgo" },
                    { 5, "Todo riesgo con monto fijo a cargo del asegurado.", "Todo Riesgo con Franquicia" }
                });

            migrationBuilder.InsertData(
                table: "TiposPoliza",
                columns: new[] { "Id", "Descripcion", "Nombre" },
                values: new object[,]
                {
                    { 1, "Un vehículo, un asegurado.", "Individual" },
                    { 2, "Múltiples vehículos bajo una sola póliza.", "Flota" },
                    { 3, "Pago mensual, trimestral o semestral.", "Por Cuotas" },
                    { 4, "Pago anual único con descuento.", "Contado" },
                    { 5, "Modificación de una póliza existente (cambio de vehículo, datos, cobertura)", "Endoso" }
                });

            migrationBuilder.InsertData(
                table: "TiposVehiculo",
                columns: new[] { "Id", "Nombre" },
                values: new object[,]
                {
                    { 1, "Auto" },
                    { 2, "Moto" },
                    { 3, "Camioneta / SUV" },
                    { 4, "Vehículo Comercial" },
                    { 5, "Vehículo de Colección" }
                });

            migrationBuilder.InsertData(
                table: "TiposSeguro",
                columns: new[] { "Id", "TipoCoberturaId", "TipoVehiculoId" },
                values: new object[,]
                {
                    { 1, 1, 1 },
                    { 2, 2, 1 },
                    { 3, 3, 1 },
                    { 4, 4, 1 },
                    { 5, 5, 1 },
                    { 6, 1, 2 },
                    { 7, 2, 2 },
                    { 8, 4, 2 },
                    { 9, 1, 3 },
                    { 10, 2, 3 },
                    { 11, 3, 3 },
                    { 12, 4, 3 },
                    { 13, 5, 3 },
                    { 14, 1, 4 },
                    { 15, 2, 4 },
                    { 16, 4, 4 },
                    { 17, 1, 5 },
                    { 18, 4, 5 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_TiposSeguro_TipoCoberturaId",
                table: "TiposSeguro",
                column: "TipoCoberturaId");

            migrationBuilder.CreateIndex(
                name: "IX_TiposSeguro_TipoVehiculoId",
                table: "TiposSeguro",
                column: "TipoVehiculoId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "EstadosPoliza");

            migrationBuilder.DropTable(
                name: "TiposPoliza");

            migrationBuilder.DropTable(
                name: "TiposSeguro");

            migrationBuilder.DropTable(
                name: "TiposCobertura");

            migrationBuilder.DropTable(
                name: "TiposVehiculo");
        }
    }
}
