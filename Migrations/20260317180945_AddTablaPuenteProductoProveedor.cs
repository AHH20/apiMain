using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AbarrotesRS.Migrations
{
    /// <inheritdoc />
    public partial class AddTablaPuenteProductoProveedor : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ProductoProveedor",
                columns: table => new
                {
                    claveProducto = table.Column<string>(type: "varchar(18)", nullable: false),
                    claveProveedor = table.Column<string>(type: "varchar(18)", nullable: false),
                    presentacion = table.Column<string>(type: "varchar(20)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProductoProveedor", x => new { x.claveProducto, x.claveProveedor });
                    table.ForeignKey(
                        name: "FK_ProductoProveedor_Productos_claveProducto",
                        column: x => x.claveProducto,
                        principalTable: "Productos",
                        principalColumn: "claveProducto",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ProductoProveedor_Proveedores_claveProveedor",
                        column: x => x.claveProveedor,
                        principalTable: "Proveedores",
                        principalColumn: "claveProveedor",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ProductoProveedor_claveProveedor",
                table: "ProductoProveedor",
                column: "claveProveedor");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ProductoProveedor");
        }
    }
}
