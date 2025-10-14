using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class Add_AuthAndResident_Indexes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_RegistroResidentes_Apellido",
                table: "RegistroResidentes",
                column: "res_Apellido");

            migrationBuilder.CreateIndex(
                name: "IX_ControlUsuarios_NombreCuenta",
                table: "ControlUsuarios",
                column: "usr_NombreCuenta",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ControlUsuarios_Rol",
                table: "ControlUsuarios",
                column: "usr_Rol");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_RegistroResidentes_Apellido",
                table: "RegistroResidentes");

            migrationBuilder.DropIndex(
                name: "IX_ControlUsuarios_NombreCuenta",
                table: "ControlUsuarios");

            migrationBuilder.DropIndex(
                name: "IX_ControlUsuarios_Rol",
                table: "ControlUsuarios");
        }
    }
}
