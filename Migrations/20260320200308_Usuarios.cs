using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AbarrotesRS.Migrations
{
    /// <inheritdoc />
    public partial class Usuarios : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Usuarios",
                columns: table => new
                {
                    UsuarioId = table.Column<string>(type: "varchar", nullable: false, defaultValueSql: "generar_clave_Usuario()"),
                    NombreUsuario = table.Column<string>(type: "varchar(70)", nullable: false),
                    ApellidoPaterno = table.Column<string>(type: "varchar(70)", nullable: false),
                    ApellidoMaterno = table.Column<string>(type: "varchar(70)", nullable: false),
                    Telefono = table.Column<string>(type: "varchar(15)", nullable: false),
                    CorreoElectronico = table.Column<string>(type: "varchar(150)", nullable: false),
                    Contrasena = table.Column<string>(type: "varchar(256)", nullable: false),
                    Rol = table.Column<string>(type: "varchar(50)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UsuarioId", x => x.UsuarioId);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Usuarios");
        }
    }
}
