using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AbarrotesRS.Migrations
{
    /// <inheritdoc />
    public partial class AgregarEquivalenciasUnidad : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "EquivalenciasUnidad",
                columns: table => new
                {
                    claveProducto = table.Column<string>(type: "varchar(18)", nullable: false),
                    claveUnidadCompra = table.Column<string>(type: "varchar(18)", nullable: false),
                    factor_conversion = table.Column<decimal>(type: "numeric", nullable: false),
                    unidad_base = table.Column<string>(type: "nombre_unidad_enum", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EquivalenciasUnidad", x => new { x.claveProducto, x.claveUnidadCompra });
                    table.ForeignKey(
                        name: "FK_EquivalenciasUnidad_Productos_claveProducto",
                        column: x => x.claveProducto,
                        principalTable: "Productos",
                        principalColumn: "claveProducto",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_EquivalenciasUnidad_UnidadCompras_claveUnidadCompra",
                        column: x => x.claveUnidadCompra,
                        principalTable: "UnidadCompras",
                        principalColumn: "claveUnidadCompra",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_EquivalenciasUnidad_claveUnidadCompra",
                table: "EquivalenciasUnidad",
                column: "claveUnidadCompra");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "EquivalenciasUnidad");
        }
    }
}
