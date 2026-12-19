using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ParcelFlow.Infrastructure.Persistence.Migrations;

/// <inheritdoc />
public partial class _20261219122746_ProductMultipleCategories : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "ProductCategoryLinks",
            columns: table => new
            {
                ProductId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                ProductCategoryId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ProductCategoryLinks", x => new { x.ProductId, x.ProductCategoryId });
                table.ForeignKey(
                    name: "FK_ProductCategoryLinks_ProductCategories_ProductCategoryId",
                    column: x => x.ProductCategoryId,
                    principalTable: "ProductCategories",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_ProductCategoryLinks_Products_ProductId",
                    column: x => x.ProductId,
                    principalTable: "Products",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_ProductCategoryLinks_ProductCategoryId",
            table: "ProductCategoryLinks",
            column: "ProductCategoryId");

        migrationBuilder.Sql(
            @"INSERT INTO ProductCategoryLinks (ProductId, ProductCategoryId)
              SELECT Id, ProductCategoryId FROM Products");

        migrationBuilder.DropForeignKey(
            name: "FK_Products_ProductCategories_ProductCategoryId",
            table: "Products");

        migrationBuilder.DropIndex(
            name: "IX_Products_ProductCategoryId",
            table: "Products");

        migrationBuilder.DropColumn(
            name: "ProductCategoryId",
            table: "Products");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<Guid>(
            name: "ProductCategoryId",
            table: "Products",
            type: "uniqueidentifier",
            nullable: false,
            defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

        migrationBuilder.Sql(
            @"UPDATE p SET ProductCategoryId = (
                SELECT TOP 1 l.ProductCategoryId FROM ProductCategoryLinks l
                WHERE l.ProductId = p.Id ORDER BY l.ProductCategoryId)
              FROM Products p
              WHERE p.ProductCategoryId = '00000000-0000-0000-0000-000000000000'
                AND EXISTS (SELECT 1 FROM ProductCategoryLinks l WHERE l.ProductId = p.Id)");

        migrationBuilder.CreateIndex(
            name: "IX_Products_ProductCategoryId",
            table: "Products",
            column: "ProductCategoryId");

        migrationBuilder.AddForeignKey(
            name: "FK_Products_ProductCategories_ProductCategoryId",
            table: "Products",
            column: "ProductCategoryId",
            principalTable: "ProductCategories",
            principalColumn: "Id",
            onDelete: ReferentialAction.Restrict);

        migrationBuilder.DropTable(
            name: "ProductCategoryLinks");
    }
}
