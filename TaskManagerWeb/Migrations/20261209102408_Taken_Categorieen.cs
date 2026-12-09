using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TaskManagerWeb.Migrations;

/// <inheritdoc />
public partial class _20261209102408_Taken_Categorieen : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "Categorie",
            table: "Taken");

        migrationBuilder.AddColumn<int>(
            name: "CategorieId",
            table: "Taken",
            type: "int",
            nullable: false,
            defaultValue: 0);

        migrationBuilder.CreateIndex(
            name: "IX_Taken_CategorieId",
            table: "Taken",
            column: "CategorieId");

        migrationBuilder.AddForeignKey(
            name: "FK_Taken_Categorieen_CategorieId",
            table: "Taken",
            column: "CategorieId",
            principalTable: "Categorieen",
            principalColumn: "Id",
            onDelete: ReferentialAction.Cascade);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_Taken_Categorieen_CategorieId",
            table: "Taken");

        migrationBuilder.DropIndex(
            name: "IX_Taken_CategorieId",
            table: "Taken");

        migrationBuilder.DropColumn(
            name: "CategorieId",
            table: "Taken");

        migrationBuilder.AddColumn<string>(
            name: "Categorie",
            table: "Taken",
            type: "nvarchar(max)",
            nullable: false,
            defaultValue: "");
    }
}
