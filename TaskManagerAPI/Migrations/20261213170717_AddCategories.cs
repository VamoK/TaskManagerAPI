using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TaskManagerAPI.Migrations;

/// <inheritdoc />
public partial class _20261213170717_AddCategories : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<int>(
            name: "CategoryId",
            table: "Tasks",
            type: "int",
            nullable: true);

        migrationBuilder.CreateTable(
            name: "Category",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Category", x => x.Id);
            });

        migrationBuilder.CreateIndex(
            name: "IX_Tasks_CategoryId",
            table: "Tasks",
            column: "CategoryId");

        migrationBuilder.AddForeignKey(
            name: "FK_Tasks_Category_CategoryId",
            table: "Tasks",
            column: "CategoryId",
            principalTable: "Category",
            principalColumn: "Id",
            onDelete: ReferentialAction.SetNull);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_Tasks_Category_CategoryId",
            table: "Tasks");

        migrationBuilder.DropTable(
            name: "Category");

        migrationBuilder.DropIndex(
            name: "IX_Tasks_CategoryId",
            table: "Tasks");

        migrationBuilder.DropColumn(
            name: "CategoryId",
            table: "Tasks");
    }
}
