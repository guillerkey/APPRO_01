using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class FixTableNamesToSingular : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameTable(
                name: "Usuarios",
                newName: "Usuario");

            migrationBuilder.RenameTable(
                name: "Membresias",
                newName: "Membresia");

            migrationBuilder.RenameTable(
                name: "MembresiasUsuarios",
                newName: "MembresiaUsuario");

            migrationBuilder.RenameTable(
                name: "TiposUsuario",
                newName: "TipoUsuario");
        }


        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameTable(
                name: "Usuario",
                newName: "Usuarios");

            migrationBuilder.RenameTable(
                name: "Membresia",
                newName: "Membresias");

            migrationBuilder.RenameTable(
                name: "MembresiaUsuario",
                newName: "MembresiasUsuarios");

            migrationBuilder.RenameTable(
                name: "TipoUsuario",
                newName: "TiposUsuario");
        }

    }
}
