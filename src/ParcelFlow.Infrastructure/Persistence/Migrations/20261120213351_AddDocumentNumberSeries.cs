using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ParcelFlow.Infrastructure.Persistence.Migrations;

/// <inheritdoc />
public partial class _20261120213351_AddDocumentNumberSeries : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "DocumentNumberSeries",
            columns: table => new
            {
                Series = table.Column<string>(type: "nvarchar(16)", maxLength: 16, nullable: false),
                PeriodYear = table.Column<int>(type: "int", nullable: false),
                NextValue = table.Column<long>(type: "bigint", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_DocumentNumberSeries", x => new { x.Series, x.PeriodYear });
            });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "DocumentNumberSeries");
    }
}
