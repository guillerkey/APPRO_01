using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddAuthenticationAdjustments : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Ajustar columna Tipo para permitir índice unique
            migrationBuilder.AlterColumn<string>(
                name: "Tipo",
                table: "TipoUsuario",
                type: "nvarchar(450)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            // Índice único en Usuario.Email
            migrationBuilder.CreateIndex(
                name: "IX_Usuario_Email",
                table: "Usuario",
                column: "Email",
                unique: true);

            // Índice único en TipoUsuario.Tipo
            migrationBuilder.CreateIndex(
                name: "IX_TipoUsuario_Tipo",
                table: "TipoUsuario",
                column: "Tipo",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Usuario_Email",
                table: "Usuario");

            migrationBuilder.DropIndex(
                name: "IX_TipoUsuario_Tipo",
                table: "TipoUsuario");

            migrationBuilder.AlterColumn<string>(
                name: "Tipo",
                table: "TipoUsuario",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");
        }

    }
}
