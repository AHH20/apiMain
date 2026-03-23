using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AbarrotesRS.Migrations
{
    /// <inheritdoc />
    public partial class InicialPedidos : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "clavePedido",
                table: "Pedidos",
                type: "varchar(18)",
                nullable: false,
                defaultValueSql: "generar_clave_pedido()",
                oldClrType: typeof(string),
                oldType: "varchar(18)");

            migrationBuilder.AlterColumn<string>(
                name: "claveEmpleado",
                table: "Empleados",
                type: "varchar(18)",
                nullable: false,
                defaultValueSql: "generar_clave_empleado()",
                oldClrType: typeof(string),
                oldType: "varchar(18)");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "clavePedido",
                table: "Pedidos",
                type: "varchar(18)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "varchar(18)",
                oldDefaultValueSql: "generar_clave_pedido()");

            migrationBuilder.AlterColumn<string>(
                name: "claveEmpleado",
                table: "Empleados",
                type: "varchar(18)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "varchar(18)",
                oldDefaultValueSql: "generar_clave_empleado()");
        }
    }
}
