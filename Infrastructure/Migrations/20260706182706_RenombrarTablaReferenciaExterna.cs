using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class RenombrarTablaReferenciaExterna : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_ReferenciaExterna",
                table: "ReferenciaExterna");

            migrationBuilder.RenameTable(
                name: "ReferenciaExterna",
                newName: "ReferenciasExternas");

            migrationBuilder.RenameIndex(
                name: "IX_ReferenciaExterna_Origen_TipoEntidad_ExternalId",
                table: "ReferenciasExternas",
                newName: "IX_ReferenciasExternas_Origen_TipoEntidad_ExternalId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_ReferenciasExternas",
                table: "ReferenciasExternas",
                column: "Id");

            migrationBuilder.CreateTable(
                name: "Marcas",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Nombre = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Marcas", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Modelos",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    MarcaId = table.Column<int>(type: "INTEGER", nullable: false),
                    Nombre = table.Column<string>(type: "TEXT", nullable: false)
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

            migrationBuilder.CreateIndex(
                name: "IX_Modelos_MarcaId",
                table: "Modelos",
                column: "MarcaId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Modelos");

            migrationBuilder.DropTable(
                name: "Marcas");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ReferenciasExternas",
                table: "ReferenciasExternas");

            migrationBuilder.RenameTable(
                name: "ReferenciasExternas",
                newName: "ReferenciaExterna");

            migrationBuilder.RenameIndex(
                name: "IX_ReferenciasExternas_Origen_TipoEntidad_ExternalId",
                table: "ReferenciaExterna",
                newName: "IX_ReferenciaExterna_Origen_TipoEntidad_ExternalId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_ReferenciaExterna",
                table: "ReferenciaExterna",
                column: "Id");
        }
    }
}
