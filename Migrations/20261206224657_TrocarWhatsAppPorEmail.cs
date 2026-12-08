using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AmigoOculto.Migrations
{
    /// <inheritdoc />
    public partial class TrocarWhatsAppPorEmail : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Participantes_GrupoId_Telefone",
                table: "Participantes");

            migrationBuilder.DropColumn(
                name: "Telefone",
                table: "Participantes");

            migrationBuilder.RenameColumn(
                name: "AutorizaWhatsApp",
                table: "Participantes",
                newName: "AutorizaEmail");

            migrationBuilder.AddColumn<string>(
                name: "Email",
                table: "Participantes",
                type: "TEXT",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Participantes_GrupoId_Email",
                table: "Participantes",
                columns: new[] { "GrupoId", "Email" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Participantes_GrupoId_Email",
                table: "Participantes");

            migrationBuilder.DropColumn(
                name: "Email",
                table: "Participantes");

            migrationBuilder.RenameColumn(
                name: "AutorizaEmail",
                table: "Participantes",
                newName: "AutorizaWhatsApp");

            migrationBuilder.AddColumn<string>(
                name: "Telefone",
                table: "Participantes",
                type: "TEXT",
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateIndex(
                name: "IX_Participantes_GrupoId_Telefone",
                table: "Participantes",
                columns: new[] { "GrupoId", "Telefone" },
                unique: true);
        }
    }
}
