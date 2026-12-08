using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AmigoOculto.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Grupos",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    Nome = table.Column<string>(type: "TEXT", nullable: false),
                    ValorMinimo = table.Column<decimal>(type: "TEXT", nullable: false),
                    ValorMaximo = table.Column<decimal>(type: "TEXT", nullable: false),
                    DataConfraternizacao = table.Column<DateTime>(type: "TEXT", nullable: false),
                    SorteioRealizado = table.Column<bool>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Grupos", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Participantes",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    Nome = table.Column<string>(type: "TEXT", nullable: false),
                    Telefone = table.Column<string>(type: "TEXT", nullable: false),
                    AutorizaWhatsApp = table.Column<bool>(type: "INTEGER", nullable: false),
                    GrupoId = table.Column<Guid>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Participantes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Participantes_Grupos_GrupoId",
                        column: x => x.GrupoId,
                        principalTable: "Grupos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Sorteios",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    GrupoId = table.Column<Guid>(type: "TEXT", nullable: false),
                    ParticipanteId = table.Column<Guid>(type: "TEXT", nullable: false),
                    AmigoOcultoId = table.Column<Guid>(type: "TEXT", nullable: false),
                    MensagemEnviada = table.Column<bool>(type: "INTEGER", nullable: false),
                    DataEnvio = table.Column<DateTime>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Sorteios", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Sorteios_Grupos_GrupoId",
                        column: x => x.GrupoId,
                        principalTable: "Grupos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Sorteios_Participantes_AmigoOcultoId",
                        column: x => x.AmigoOcultoId,
                        principalTable: "Participantes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Sorteios_Participantes_ParticipanteId",
                        column: x => x.ParticipanteId,
                        principalTable: "Participantes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "SugestoesPresentes",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    ParticipanteId = table.Column<Guid>(type: "TEXT", nullable: false),
                    Descricao = table.Column<string>(type: "TEXT", nullable: false),
                    Link = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SugestoesPresentes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SugestoesPresentes_Participantes_ParticipanteId",
                        column: x => x.ParticipanteId,
                        principalTable: "Participantes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Participantes_GrupoId_Telefone",
                table: "Participantes",
                columns: new[] { "GrupoId", "Telefone" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Sorteios_AmigoOcultoId",
                table: "Sorteios",
                column: "AmigoOcultoId");

            migrationBuilder.CreateIndex(
                name: "IX_Sorteios_GrupoId_AmigoOcultoId",
                table: "Sorteios",
                columns: new[] { "GrupoId", "AmigoOcultoId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Sorteios_GrupoId_ParticipanteId",
                table: "Sorteios",
                columns: new[] { "GrupoId", "ParticipanteId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Sorteios_ParticipanteId",
                table: "Sorteios",
                column: "ParticipanteId");

            migrationBuilder.CreateIndex(
                name: "IX_SugestoesPresentes_ParticipanteId",
                table: "SugestoesPresentes",
                column: "ParticipanteId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Sorteios");

            migrationBuilder.DropTable(
                name: "SugestoesPresentes");

            migrationBuilder.DropTable(
                name: "Participantes");

            migrationBuilder.DropTable(
                name: "Grupos");
        }
    }
}
