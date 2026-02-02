using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AtendeFlux.Infrastructure.Data.Migrations;

/// <summary>Migration para tabela ConfiguracaoSistema (parametrização pelo admin).</summary>
[Migration("20250202100000_ConfiguracaoSistema")]
public partial class ConfiguracaoSistema : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "ConfiguracoesSistema",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false),
                Chave = table.Column<string>(type: "varchar(200)", maxLength: 200, nullable: false)
                    .Annotation("MySql:CharSet", "utf8mb4"),
                Valor = table.Column<string>(type: "varchar(2000)", maxLength: 2000, nullable: true)
                    .Annotation("MySql:CharSet", "utf8mb4")
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ConfiguracoesSistema", x => x.Id);
            })
            .Annotation("MySql:CharSet", "utf8mb4");

        migrationBuilder.CreateIndex(
            name: "IX_ConfiguracoesSistema_Chave",
            table: "ConfiguracoesSistema",
            column: "Chave",
            unique: true);

        migrationBuilder.Sql("ALTER TABLE ConfiguracoesSistema MODIFY COLUMN Id INT AUTO_INCREMENT");
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(name: "ConfiguracoesSistema");
    }
}
