using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AtendeFlux.Infrastructure.Data.Migrations;

/// <summary>Migration para RefreshToken e colunas de reset de senha em Usuarios (ROADMAP 1.1 Segurança).</summary>
[Migration("20250202000000_RefreshTokenEResetSenha")]
public partial class RefreshTokenEResetSenha : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "RefreshTokens",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                UsuarioId = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                Token = table.Column<string>(type: "varchar(500)", maxLength: 500, nullable: false)
                    .Annotation("MySql:CharSet", "utf8mb4"),
                ExpiraEm = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                CriadoEm = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                Revogado = table.Column<bool>(type: "tinyint(1)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_RefreshTokens", x => x.Id);
                table.ForeignKey(
                    name: "FK_RefreshTokens_Usuarios_UsuarioId",
                    column: x => x.UsuarioId,
                    principalTable: "Usuarios",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            })
            .Annotation("MySql:CharSet", "utf8mb4");

        migrationBuilder.CreateIndex(
            name: "IX_RefreshTokens_Token",
            table: "RefreshTokens",
            column: "Token",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_RefreshTokens_UsuarioId",
            table: "RefreshTokens",
            column: "UsuarioId");

        migrationBuilder.AddColumn<string>(
            name: "ResetSenhaToken",
            table: "Usuarios",
            type: "varchar(500)",
            maxLength: 500,
            nullable: true)
            .Annotation("MySql:CharSet", "utf8mb4");

        migrationBuilder.AddColumn<DateTime>(
            name: "ResetSenhaTokenExpira",
            table: "Usuarios",
            type: "datetime(6)",
            nullable: true);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(name: "RefreshTokens");
        migrationBuilder.DropColumn(
            name: "ResetSenhaToken",
            table: "Usuarios");
        migrationBuilder.DropColumn(
            name: "ResetSenhaTokenExpira",
            table: "Usuarios");
    }
}
