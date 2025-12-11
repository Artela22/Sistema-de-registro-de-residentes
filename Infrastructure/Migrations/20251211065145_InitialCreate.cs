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
                    usr_Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    usr_NombreCuenta = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    usr_ClaveHash = table.Column<string>(type: "TEXT", nullable: false),
                    usr_Rol = table.Column<string>(type: "TEXT", maxLength: 20, nullable: false),
                    usr_Activo = table.Column<bool>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ControlUsuarios", x => x.usr_Id);
                });

            migrationBuilder.CreateTable(
                name: "RegistroResidentes",
                columns: table => new
                {
                    res_Cedula = table.Column<string>(type: "TEXT", maxLength: 20, nullable: false),
                    res_Nombre = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    res_Apellido = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    res_Direccion = table.Column<string>(type: "TEXT", maxLength: 150, nullable: false),
                    res_Telefono = table.Column<string>(type: "TEXT", maxLength: 20, nullable: false),
                    res_Correo = table.Column<string>(type: "TEXT", maxLength: 80, nullable: false),
                    res_Observaciones = table.Column<string>(type: "TEXT", maxLength: 600, nullable: false),
                    res_FechaRegistro = table.Column<DateTime>(type: "TEXT", nullable: false),
                    res_FechaUltimaEdicion = table.Column<DateTime>(type: "TEXT", nullable: false),
                    res_FotoPath = table.Column<string>(type: "TEXT", maxLength: 260, nullable: true),
                    res_QrPath = table.Column<string>(type: "TEXT", maxLength: 260, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RegistroResidentes", x => x.res_Cedula);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ControlUsuarios_NombreCuenta",
                table: "ControlUsuarios",
                column: "usr_NombreCuenta",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ControlUsuarios_Rol",
                table: "ControlUsuarios",
                column: "usr_Rol");

            migrationBuilder.CreateIndex(
                name: "IX_RegistroResidentes_Apellido",
                table: "RegistroResidentes",
                column: "res_Apellido");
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
