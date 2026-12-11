using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ParcelFlow.Infrastructure.Persistence.Migrations;

/// <inheritdoc />
public partial class _20261122180630_AddExceptionReasonCodesAndPackageTypeIsActive : Migration
{
    private static readonly Guid DamagedOuterReasonId = Guid.Parse("22222222-2222-2222-2222-222222222201");
    private static readonly Guid MissingItemReasonId = Guid.Parse("22222222-2222-2222-2222-222222222202");
    private static readonly Guid WrongAddressReasonId = Guid.Parse("22222222-2222-2222-2222-222222222203");
    private static readonly Guid CarrierDelayReasonId = Guid.Parse("22222222-2222-2222-2222-222222222204");
    private static readonly Guid OtherReasonId = Guid.Parse("22222222-2222-2222-2222-222222222205");

    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<bool>(
            name: "IsActive",
            table: "PackageTypes",
            type: "bit",
            nullable: false,
            defaultValue: true);

        migrationBuilder.AddColumn<string>(
            name: "Notes",
            table: "ExceptionCases",
            type: "nvarchar(1024)",
            maxLength: 1024,
            nullable: true);

        migrationBuilder.CreateTable(
            name: "ExceptionReasonCodes",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                Code = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: false),
                Name = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ExceptionReasonCodes", x => x.Id);
            });

        migrationBuilder.CreateIndex(
            name: "IX_ExceptionReasonCodes_Code",
            table: "ExceptionReasonCodes",
            column: "Code",
            unique: true);

        migrationBuilder.InsertData(
            table: "ExceptionReasonCodes",
            columns: ["Id", "Code", "Name", "IsActive"],
            values: new object[,]
            {
                { DamagedOuterReasonId, "DAMAGED_OUTER", "Uszkodzone opakowanie zewnętrzne", true },
                { MissingItemReasonId, "MISSING_ITEM", "Brakujący towar", true },
                { WrongAddressReasonId, "WRONG_ADDRESS", "Błędny adres", true },
                { CarrierDelayReasonId, "CARRIER_DELAY", "Opóźnienie przewoźnika", true },
                { OtherReasonId, "OTHER", "Inne", true },
            });

        migrationBuilder.AddColumn<Guid>(
            name: "ExceptionReasonCodeId",
            table: "ExceptionCases",
            type: "uniqueidentifier",
            nullable: true);

        // Match free-text Reason to catalogue Name when possible; otherwise OTHER.
        // Preserve unmatched free-text in Notes; then snapshot Reason from catalogue Name.
        migrationBuilder.Sql($"""
            UPDATE ec
            SET ExceptionReasonCodeId = COALESCE(matched.Id, '{OtherReasonId}'),
                Notes = CASE
                    WHEN ec.Notes IS NOT NULL AND LEN(LTRIM(RTRIM(ec.Notes))) > 0 THEN ec.Notes
                    WHEN matched.Id IS NULL AND ec.Reason IS NOT NULL AND LEN(LTRIM(RTRIM(ec.Reason))) > 0 THEN ec.Reason
                    ELSE ec.Notes
                END
            FROM ExceptionCases AS ec
            OUTER APPLY (
                SELECT TOP (1) r.Id
                FROM ExceptionReasonCodes AS r
                WHERE r.Name = LTRIM(RTRIM(ec.Reason))
            ) AS matched
            WHERE ec.ExceptionReasonCodeId IS NULL;

            UPDATE ec
            SET Reason = r.Name
            FROM ExceptionCases AS ec
            INNER JOIN ExceptionReasonCodes AS r ON r.Id = ec.ExceptionReasonCodeId;
            """);

        migrationBuilder.AlterColumn<Guid>(
            name: "ExceptionReasonCodeId",
            table: "ExceptionCases",
            type: "uniqueidentifier",
            nullable: false,
            oldClrType: typeof(Guid),
            oldType: "uniqueidentifier",
            oldNullable: true);

        migrationBuilder.CreateIndex(
            name: "IX_ExceptionCases_ExceptionReasonCodeId",
            table: "ExceptionCases",
            column: "ExceptionReasonCodeId");

        migrationBuilder.AddForeignKey(
            name: "FK_ExceptionCases_ExceptionReasonCodes_ExceptionReasonCodeId",
            table: "ExceptionCases",
            column: "ExceptionReasonCodeId",
            principalTable: "ExceptionReasonCodes",
            principalColumn: "Id",
            onDelete: ReferentialAction.Restrict);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_ExceptionCases_ExceptionReasonCodes_ExceptionReasonCodeId",
            table: "ExceptionCases");

        migrationBuilder.DropTable(
            name: "ExceptionReasonCodes");

        migrationBuilder.DropIndex(
            name: "IX_ExceptionCases_ExceptionReasonCodeId",
            table: "ExceptionCases");

        migrationBuilder.DropColumn(
            name: "IsActive",
            table: "PackageTypes");

        migrationBuilder.DropColumn(
            name: "ExceptionReasonCodeId",
            table: "ExceptionCases");

        migrationBuilder.DropColumn(
            name: "Notes",
            table: "ExceptionCases");
    }
}
