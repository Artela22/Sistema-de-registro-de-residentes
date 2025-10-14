using Core.Helpers;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations   // <- ESTE namespace
{
    public partial class Seed_DefaultUsers : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            var adminHash = PasswordHelper.HashPassword("Admin@123");
            var guardHash = PasswordHelper.HashPassword("Guardia@123");

            migrationBuilder.Sql($@"
IF NOT EXISTS (SELECT 1 FROM ControlUsuarios WHERE usr_NombreCuenta = 'admin')
BEGIN
    INSERT INTO ControlUsuarios (usr_NombreCuenta, usr_ClaveHash, usr_Rol, usr_Activo)
    VALUES ('admin', '{adminHash}', 'ADMIN', 1);
END

IF NOT EXISTS (SELECT 1 FROM ControlUsuarios WHERE usr_NombreCuenta = 'guard1')
BEGIN
    INSERT INTO ControlUsuarios (usr_NombreCuenta, usr_ClaveHash, usr_Rol, usr_Activo)
    VALUES ('guard1', '{guardHash}', 'GUARDIA', 1);
END
");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
DELETE FROM ControlUsuarios
WHERE usr_NombreCuenta IN ('admin','guard1');
");
        }
    }
}
