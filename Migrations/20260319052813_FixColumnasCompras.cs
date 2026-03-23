using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AbarrotesRS.Migrations
{
    /// <inheritdoc />
    public partial class FixColumnasCompras : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_comprapedido_Entregas_EntregaclaveEntrega",
                table: "comprapedido");

            migrationBuilder.DropForeignKey(
                name: "FK_Compras_Empleados_EmpleadoclaveEmpleado",
                table: "Compras");

            migrationBuilder.DropIndex(
                name: "IX_Compras_EmpleadoclaveEmpleado",
                table: "Compras");

            migrationBuilder.DropPrimaryKey(
                name: "PK_comprapedido",
                table: "comprapedido");

            migrationBuilder.DropIndex(
                name: "IX_comprapedido_EntregaclaveEntrega",
                table: "comprapedido");

            migrationBuilder.DropPrimaryKey(
                name: "PK_compradirecta",
                table: "compradirecta");

            migrationBuilder.DropColumn(
                name: "EmpleadoclaveEmpleado",
                table: "Compras");

            migrationBuilder.DropColumn(
                name: "EntregaclaveEntrega",
                table: "comprapedido");

            migrationBuilder.AddPrimaryKey(
                name: "PK_CompraPedido",
                table: "comprapedido",
                column: "claveCompra");

            migrationBuilder.AddPrimaryKey(
                name: "PK_CompraDirecta",
                table: "compradirecta",
                column: "claveCompra");

            migrationBuilder.CreateIndex(
                name: "IX_Compras_ClaveEmpleado",
                table: "Compras",
                column: "ClaveEmpleado");

            migrationBuilder.CreateIndex(
                name: "IX_comprapedido_claveEntrega",
                table: "comprapedido",
                column: "claveEntrega");

            migrationBuilder.AddForeignKey(
                name: "FK_comprapedido_Entregas_claveEntrega",
                table: "comprapedido",
                column: "claveEntrega",
                principalTable: "Entregas",
                principalColumn: "claveEntrega",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Compras_Empleados_ClaveEmpleado",
                table: "Compras",
                column: "ClaveEmpleado",
                principalTable: "Empleados",
                principalColumn: "claveEmpleado",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_comprapedido_Entregas_claveEntrega",
                table: "comprapedido");

            migrationBuilder.DropForeignKey(
                name: "FK_Compras_Empleados_ClaveEmpleado",
                table: "Compras");

            migrationBuilder.DropIndex(
                name: "IX_Compras_ClaveEmpleado",
                table: "Compras");

            migrationBuilder.DropPrimaryKey(
                name: "PK_CompraPedido",
                table: "comprapedido");

            migrationBuilder.DropIndex(
                name: "IX_comprapedido_claveEntrega",
                table: "comprapedido");

            migrationBuilder.DropPrimaryKey(
                name: "PK_CompraDirecta",
                table: "compradirecta");

            migrationBuilder.AddColumn<string>(
                name: "EmpleadoclaveEmpleado",
                table: "Compras",
                type: "varchar(18)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EntregaclaveEntrega",
                table: "comprapedido",
                type: "varchar(18)",
                nullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_comprapedido",
                table: "comprapedido",
                column: "claveCompra");

            migrationBuilder.AddPrimaryKey(
                name: "PK_compradirecta",
                table: "compradirecta",
                column: "claveCompra");

            migrationBuilder.CreateIndex(
                name: "IX_Compras_EmpleadoclaveEmpleado",
                table: "Compras",
                column: "EmpleadoclaveEmpleado");

            migrationBuilder.CreateIndex(
                name: "IX_comprapedido_EntregaclaveEntrega",
                table: "comprapedido",
                column: "EntregaclaveEntrega");

            migrationBuilder.AddForeignKey(
                name: "FK_comprapedido_Entregas_EntregaclaveEntrega",
                table: "comprapedido",
                column: "EntregaclaveEntrega",
                principalTable: "Entregas",
                principalColumn: "claveEntrega");

            migrationBuilder.AddForeignKey(
                name: "FK_Compras_Empleados_EmpleadoclaveEmpleado",
                table: "Compras",
                column: "EmpleadoclaveEmpleado",
                principalTable: "Empleados",
                principalColumn: "claveEmpleado");
        }
    }
}
