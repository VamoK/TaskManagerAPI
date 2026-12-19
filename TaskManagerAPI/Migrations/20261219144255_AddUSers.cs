using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TaskManagerAPI.Migrations;

/// <inheritdoc />
public partial class _20261219144255_AddUSers : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_Tasks_Category_CategoryId",
            table: "Tasks");

        migrationBuilder.DropPrimaryKey(
            name: "PK_Category",
            table: "Category");

        migrationBuilder.RenameTable(
            name: "Category",
            newName: "Categories");

        migrationBuilder.AddPrimaryKey(
            name: "PK_Categories",
            table: "Categories",
            column: "Id");

        migrationBuilder.CreateTable(
            name: "Users",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Email = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                PasswordHash = table.Column<string>(type: "nvarchar(max)", nullable: false),
                CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Users", x => x.Id);
            });

        migrationBuilder.CreateIndex(
            name: "IX_Users_Email",
            table: "Users",
            column: "Email",
            unique: true);

        migrationBuilder.AddForeignKey(
            name: "FK_Tasks_Categories_CategoryId",
            table: "Tasks",
            column: "CategoryId",
            principalTable: "Categories",
            principalColumn: "Id",
            onDelete: ReferentialAction.SetNull);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_Tasks_Categories_CategoryId",
            table: "Tasks");

        migrationBuilder.DropTable(
            name: "Users");

        migrationBuilder.DropPrimaryKey(
            name: "PK_Categories",
            table: "Categories");

        migrationBuilder.RenameTable(
            name: "Categories",
            newName: "Category");

        migrationBuilder.AddPrimaryKey(
            name: "PK_Category",
            table: "Category",
            column: "Id");

        migrationBuilder.AddForeignKey(
            name: "FK_Tasks_Category_CategoryId",
            table: "Tasks",
            column: "CategoryId",
            principalTable: "Category",
            principalColumn: "Id",
            onDelete: ReferentialAction.SetNull);
    }
}
