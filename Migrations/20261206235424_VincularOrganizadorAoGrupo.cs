using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AmigoOculto.Migrations
{
    /// <inheritdoc />
    public partial class VincularOrganizadorAoGrupo : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "OrganizadorId",
                table: "Grupos",
                type: "TEXT",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Grupos_OrganizadorId",
                table: "Grupos",
                column: "OrganizadorId");

            migrationBuilder.AddForeignKey(
                name: "FK_Grupos_AspNetUsers_OrganizadorId",
                table: "Grupos",
                column: "OrganizadorId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Grupos_AspNetUsers_OrganizadorId",
                table: "Grupos");

            migrationBuilder.DropIndex(
                name: "IX_Grupos_OrganizadorId",
                table: "Grupos");

            migrationBuilder.DropColumn(
                name: "OrganizadorId",
                table: "Grupos");
        }
    }
}
