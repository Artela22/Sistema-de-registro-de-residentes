using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ControlUsuarios",
                columns: table => new
                {
                    usr_Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    usr_NombreCuenta = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    usr_ClaveHash = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    usr_Rol = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    usr_Activo = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ControlUsuarios", x => x.usr_Id);
                });

            migrationBuilder.CreateTable(
                name: "RegistroResidentes",
                columns: table => new
                {
                    res_Cedula = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    res_Nombre = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    res_Apellido = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    res_Direccion = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    res_Telefono = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    res_Correo = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    res_Observaciones = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    res_FechaRegistro = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RegistroResidentes", x => x.res_Cedula);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ControlUsuarios");

            migrationBuilder.DropTable(
                name: "RegistroResidentes");
        }
    }
}
