using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AbarrotesRS.Migrations
{
    /// <inheritdoc />
    public partial class AgregarEquivalenciasYEntregas : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "tipo_stock",
                table: "UnidadCompras",
                type: "tipo_unidad_nuevo",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "tipo_valor_enum");

            migrationBuilder.CreateTable(
                name: "Entregas",
                columns: table => new
                {
                    claveEntrega = table.Column<string>(type: "varchar(18)", nullable: false, defaultValueSql: "generar_clave_entrega()"),
                    fecha_entrega = table.Column<DateTime>(type: "timestamp", nullable: false, defaultValueSql: "NOW()"),
                    estado = table.Column<string>(type: "varchar(20)", nullable: false),
                    total = table.Column<double>(type: "double precision", nullable: false),
                    descripcion = table.Column<string>(type: "varchar(255)", nullable: false),
                    tipo_entrega = table.Column<string>(type: "varchar(100)", nullable: false),
                    clavePedido = table.Column<string>(type: "varchar(18)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Entregas", x => x.claveEntrega);
                    table.ForeignKey(
                        name: "FK_Entregas_Pedidos_clavePedido",
                        column: x => x.clavePedido,
                        principalTable: "Pedidos",
                        principalColumn: "clavePedido",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Entregas_clavePedido",
                table: "Entregas",
                column: "clavePedido",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Entregas");

            migrationBuilder.AlterColumn<string>(
                name: "tipo_stock",
                table: "UnidadCompras",
                type: "tipo_valor_enum",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "tipo_unidad_nuevo");
        }
    }
}
