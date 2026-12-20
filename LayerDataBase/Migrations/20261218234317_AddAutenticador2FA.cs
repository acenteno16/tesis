using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LayerDataBase.Migrations
{
    /// <inheritdoc />
    public partial class AddAutenticador2FA : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "autenticadorConfigurado",
                table: "Usuario",
                type: "bit",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "secretoAutenticador",
                table: "Usuario",
                type: "varchar(100)",
                unicode: false,
                maxLength: 100,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "autenticadorConfigurado",
                table: "Usuario");

            migrationBuilder.DropColumn(
                name: "secretoAutenticador",
                table: "Usuario");
        }
    }
}
