using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AbarrotesRS.Migrations
{
    /// <inheritdoc />
    public partial class MigracionDeEntidades : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Empleados",
                columns: table => new
                {
                    claveEmpleado = table.Column<string>(type: "varchar(18)", nullable: false),
                    nombre = table.Column<string>(type: "varchar(50)", nullable: false),
                    apellido_paterno = table.Column<string>(type: "varchar(50)", nullable: false),
                    apellido_materno = table.Column<string>(type: "varchar(50)", nullable: false),
                    telefono = table.Column<string>(type: "varchar(15)", nullable: false),
                    curp = table.Column<string>(type: "varchar(18)", nullable: false),
                    estado = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Empleados", x => x.claveEmpleado);
                });

            migrationBuilder.CreateTable(
                name: "Pedidos",
                columns: table => new
                {
                    clavePedido = table.Column<string>(type: "varchar(18)", nullable: false),
                    fecha_pedido = table.Column<DateTime>(type: "timestamp", nullable: false),
                    estado = table.Column<string>(type: "varchar(20)", nullable: false),
                    observaciones = table.Column<string>(type: "varchar(150)", nullable: false),
                    claveEmpleado = table.Column<string>(type: "varchar(18)", nullable: false),
                    tipo_pedido = table.Column<string>(type: "varchar(20)", nullable: false),
                    claveProveedor = table.Column<string>(type: "varchar(18)", nullable: false),
                    total = table.Column<decimal>(type: "numeric(18,2)", nullable: false, defaultValue: 0m)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Pedidos", x => x.clavePedido);
                    table.ForeignKey(
                        name: "FK_Pedidos_Empleados_claveEmpleado",
                        column: x => x.claveEmpleado,
                        principalTable: "Empleados",
                        principalColumn: "claveEmpleado",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Pedidos_Proveedores_claveProveedor",
                        column: x => x.claveProveedor,
                        principalTable: "Proveedores",
                        principalColumn: "claveProveedor",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "DetallePedido",
                columns: table => new
                {
                    clavePedido = table.Column<string>(type: "varchar(18)", nullable: false),
                    claveProducto = table.Column<string>(type: "varchar(18)", nullable: false),
                    cantidad = table.Column<decimal>(type: "numeric(18,2)", nullable: false),
                    descripcion = table.Column<string>(type: "varchar(150)", nullable: false),
                    tipo_detalle = table.Column<string>(type: "varchar(20)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DetallePedido", x => new { x.clavePedido, x.claveProducto });
                    table.ForeignKey(
                        name: "FK_DetallePedido_Pedidos_clavePedido",
                        column: x => x.clavePedido,
                        principalTable: "Pedidos",
                        principalColumn: "clavePedido",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_DetallePedido_Productos_claveProducto",
                        column: x => x.claveProducto,
                        principalTable: "Productos",
                        principalColumn: "claveProducto",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_DetallePedido_claveProducto",
                table: "DetallePedido",
                column: "claveProducto");

            migrationBuilder.CreateIndex(
                name: "IX_Empleados_curp",
                table: "Empleados",
                column: "curp",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Pedidos_claveEmpleado",
                table: "Pedidos",
                column: "claveEmpleado");

            migrationBuilder.CreateIndex(
                name: "IX_Pedidos_claveProveedor",
                table: "Pedidos",
                column: "claveProveedor");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DetallePedido");

            migrationBuilder.DropTable(
                name: "Pedidos");

            migrationBuilder.DropTable(
                name: "Empleados");
        }
    }
}
