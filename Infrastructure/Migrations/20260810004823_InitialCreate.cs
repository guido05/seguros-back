using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Aseguradoras",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Nombre = table.Column<string>(type: "text", nullable: false),
                    ContactoComercial = table.Column<string>(type: "text", nullable: true),
                    Telefono = table.Column<string>(type: "text", nullable: true),
                    Email = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Aseguradoras", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Clientes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Nombre = table.Column<string>(type: "text", nullable: false),
                    Apellido = table.Column<string>(type: "text", nullable: false),
                    Documento = table.Column<string>(type: "text", nullable: false),
                    Telefono = table.Column<string>(type: "text", nullable: false),
                    Email = table.Column<string>(type: "text", nullable: false),
                    Domicilio = table.Column<string>(type: "text", nullable: false),
                    FechaNacimiento = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    FechaAlta = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Clientes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "EstadosCuota",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Nombre = table.Column<string>(type: "text", nullable: false),
                    Descripcion = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EstadosCuota", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "EstadosPoliza",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Nombre = table.Column<string>(type: "text", nullable: false),
                    Descripcion = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EstadosPoliza", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "EstadosSiniestro",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Nombre = table.Column<string>(type: "text", nullable: false),
                    Descripcion = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EstadosSiniestro", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Marcas",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Nombre = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Marcas", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ReferenciasExternas",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Origen = table.Column<string>(type: "text", nullable: false),
                    TipoEntidad = table.Column<string>(type: "text", nullable: false),
                    EntidadId = table.Column<int>(type: "integer", nullable: false),
                    ExternalId = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ReferenciasExternas", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TiposCobertura",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Nombre = table.Column<string>(type: "text", nullable: false),
                    Descripcion = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TiposCobertura", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TiposPoliza",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Nombre = table.Column<string>(type: "text", nullable: false),
                    Descripcion = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TiposPoliza", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TiposSiniestro",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Nombre = table.Column<string>(type: "text", nullable: false),
                    Descripcion = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TiposSiniestro", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TiposVehiculo",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Nombre = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TiposVehiculo", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Modelos",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    MarcaId = table.Column<int>(type: "integer", nullable: false),
                    Nombre = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Modelos", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Modelos_Marcas_MarcaId",
                        column: x => x.MarcaId,
                        principalTable: "Marcas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "TiposSeguro",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    TipoVehiculoId = table.Column<int>(type: "integer", nullable: false),
                    TipoCoberturaId = table.Column<int>(type: "integer", nullable: false)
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

            migrationBuilder.CreateTable(
                name: "Vehiculos",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ClienteId = table.Column<int>(type: "integer", nullable: false),
                    MarcaId = table.Column<int>(type: "integer", nullable: false),
                    ModeloId = table.Column<int>(type: "integer", nullable: false),
                    TipoVehiculoId = table.Column<int>(type: "integer", nullable: false),
                    Anio = table.Column<int>(type: "integer", nullable: false),
                    Version = table.Column<string>(type: "text", nullable: true),
                    Patente = table.Column<string>(type: "text", nullable: false),
                    Color = table.Column<string>(type: "text", nullable: true),
                    NroChasis = table.Column<string>(type: "text", nullable: true),
                    NroMotor = table.Column<string>(type: "text", nullable: true),
                    ValorAsegurado = table.Column<decimal>(type: "numeric", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Vehiculos", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Vehiculos_Clientes_ClienteId",
                        column: x => x.ClienteId,
                        principalTable: "Clientes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Vehiculos_Marcas_MarcaId",
                        column: x => x.MarcaId,
                        principalTable: "Marcas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Vehiculos_Modelos_ModeloId",
                        column: x => x.ModeloId,
                        principalTable: "Modelos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Vehiculos_TiposVehiculo_TipoVehiculoId",
                        column: x => x.TipoVehiculoId,
                        principalTable: "TiposVehiculo",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Polizas",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ClienteId = table.Column<int>(type: "integer", nullable: false),
                    VehiculoId = table.Column<int>(type: "integer", nullable: false),
                    AseguradoraId = table.Column<int>(type: "integer", nullable: false),
                    TipoPolizaId = table.Column<int>(type: "integer", nullable: false),
                    TipoCoberturaId = table.Column<int>(type: "integer", nullable: false),
                    EstadoPolizaId = table.Column<int>(type: "integer", nullable: false),
                    NroPoliza = table.Column<string>(type: "text", nullable: false),
                    Prima = table.Column<decimal>(type: "numeric", nullable: false),
                    SumaAsegurada = table.Column<decimal>(type: "numeric", nullable: false),
                    Franquicia = table.Column<decimal>(type: "numeric", nullable: true),
                    ComisionAgente = table.Column<decimal>(type: "numeric", nullable: true),
                    VigenciaDesde = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    VigenciaHasta = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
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

            migrationBuilder.CreateTable(
                name: "CuotasPoliza",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    PolizaId = table.Column<int>(type: "integer", nullable: false),
                    EstadoCuotaId = table.Column<int>(type: "integer", nullable: false),
                    NroCuota = table.Column<int>(type: "integer", nullable: false),
                    Monto = table.Column<decimal>(type: "numeric", nullable: false),
                    FechaVencimiento = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    FechaPago = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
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

            migrationBuilder.CreateTable(
                name: "Siniestros",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    PolizaId = table.Column<int>(type: "integer", nullable: false),
                    TipoSiniestroId = table.Column<int>(type: "integer", nullable: false),
                    EstadoSiniestroId = table.Column<int>(type: "integer", nullable: false),
                    Descripcion = table.Column<string>(type: "text", nullable: false),
                    FechaDenuncia = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    NroExpediente = table.Column<string>(type: "text", nullable: true),
                    MontoLiquidado = table.Column<decimal>(type: "numeric", nullable: true)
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
                table: "EstadosCuota",
                columns: new[] { "Id", "Descripcion", "Nombre" },
                values: new object[,]
                {
                    { 1, "Cuota aún no vencida ni pagada.", "Pendiente" },
                    { 2, "Cuota abonada por el cliente.", "Pagada" },
                    { 3, "Cuota impaga que superó su fecha de vencimiento.", "Vencida" }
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
                name: "IX_CuotasPoliza_EstadoCuotaId",
                table: "CuotasPoliza",
                column: "EstadoCuotaId");

            migrationBuilder.CreateIndex(
                name: "IX_CuotasPoliza_PolizaId_NroCuota",
                table: "CuotasPoliza",
                columns: new[] { "PolizaId", "NroCuota" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Modelos_MarcaId",
                table: "Modelos",
                column: "MarcaId");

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

            migrationBuilder.CreateIndex(
                name: "IX_ReferenciasExternas_Origen_TipoEntidad_ExternalId",
                table: "ReferenciasExternas",
                columns: new[] { "Origen", "TipoEntidad", "ExternalId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Siniestros_EstadoSiniestroId",
                table: "Siniestros",
                column: "EstadoSiniestroId");

            migrationBuilder.CreateIndex(
                name: "IX_Siniestros_NroExpediente",
                table: "Siniestros",
                column: "NroExpediente",
                unique: true,
                filter: "\"NroExpediente\" IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Siniestros_PolizaId",
                table: "Siniestros",
                column: "PolizaId");

            migrationBuilder.CreateIndex(
                name: "IX_Siniestros_TipoSiniestroId",
                table: "Siniestros",
                column: "TipoSiniestroId");

            migrationBuilder.CreateIndex(
                name: "IX_TiposSeguro_TipoCoberturaId",
                table: "TiposSeguro",
                column: "TipoCoberturaId");

            migrationBuilder.CreateIndex(
                name: "IX_TiposSeguro_TipoVehiculoId",
                table: "TiposSeguro",
                column: "TipoVehiculoId");

            migrationBuilder.CreateIndex(
                name: "IX_Vehiculos_ClienteId",
                table: "Vehiculos",
                column: "ClienteId");

            migrationBuilder.CreateIndex(
                name: "IX_Vehiculos_MarcaId",
                table: "Vehiculos",
                column: "MarcaId");

            migrationBuilder.CreateIndex(
                name: "IX_Vehiculos_ModeloId",
                table: "Vehiculos",
                column: "ModeloId");

            migrationBuilder.CreateIndex(
                name: "IX_Vehiculos_TipoVehiculoId",
                table: "Vehiculos",
                column: "TipoVehiculoId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CuotasPoliza");

            migrationBuilder.DropTable(
                name: "ReferenciasExternas");

            migrationBuilder.DropTable(
                name: "Siniestros");

            migrationBuilder.DropTable(
                name: "TiposSeguro");

            migrationBuilder.DropTable(
                name: "EstadosCuota");

            migrationBuilder.DropTable(
                name: "EstadosSiniestro");

            migrationBuilder.DropTable(
                name: "Polizas");

            migrationBuilder.DropTable(
                name: "TiposSiniestro");

            migrationBuilder.DropTable(
                name: "Aseguradoras");

            migrationBuilder.DropTable(
                name: "EstadosPoliza");

            migrationBuilder.DropTable(
                name: "TiposCobertura");

            migrationBuilder.DropTable(
                name: "TiposPoliza");

            migrationBuilder.DropTable(
                name: "Vehiculos");

            migrationBuilder.DropTable(
                name: "Clientes");

            migrationBuilder.DropTable(
                name: "Modelos");

            migrationBuilder.DropTable(
                name: "TiposVehiculo");

            migrationBuilder.DropTable(
                name: "Marcas");
        }
    }
}
