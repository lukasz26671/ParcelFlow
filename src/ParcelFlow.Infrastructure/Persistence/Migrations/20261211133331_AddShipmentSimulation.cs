using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ParcelFlow.Infrastructure.Persistence.Migrations;

/// <inheritdoc />
public partial class _20261211133331_AddShipmentSimulation : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "ShipmentSimulationRuns",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                Mode = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: false),
                Status = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: false),
                RangeFromUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                RangeToUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                CurrentVirtualDateUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                TurnNumber = table.Column<long>(type: "bigint", nullable: false),
                Seed = table.Column<long>(type: "bigint", nullable: false),
                SpeedMultiplier = table.Column<double>(type: "float", nullable: false),
                MaxShipmentsPerTick = table.Column<int>(type: "int", nullable: false),
                StepsCompleted = table.Column<long>(type: "bigint", nullable: false),
                DeliveredCount = table.Column<int>(type: "int", nullable: false),
                ReturnedCount = table.Column<int>(type: "int", nullable: false),
                ExceptionCount = table.Column<int>(type: "int", nullable: false),
                LastError = table.Column<string>(type: "nvarchar(1024)", maxLength: 1024, nullable: true),
                LastCompletedTurnId = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: true),
                LeaseOwner = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                LeaseUntilUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                CreatedAtUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                UpdatedAtUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ShipmentSimulationRuns", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "ShipmentSimulationDecisionLogs",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                RunId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                TurnNumber = table.Column<long>(type: "bigint", nullable: false),
                TurnId = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                ShipmentId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                TrackingNumber = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                StatusBefore = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: false),
                StatusAfter = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: false),
                Action = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: false),
                Scenario = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: true),
                VirtualTimeUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                Seed = table.Column<long>(type: "bigint", nullable: false),
                ExceptionCaseId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                CreatedAtUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ShipmentSimulationDecisionLogs", x => x.Id);
                table.ForeignKey(
                    name: "FK_ShipmentSimulationDecisionLogs_ExceptionCases_ExceptionCaseId",
                    column: x => x.ExceptionCaseId,
                    principalTable: "ExceptionCases",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.SetNull);
                table.ForeignKey(
                    name: "FK_ShipmentSimulationDecisionLogs_ShipmentSimulationRuns_RunId",
                    column: x => x.RunId,
                    principalTable: "ShipmentSimulationRuns",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_ShipmentSimulationDecisionLogs_Shipments_ShipmentId",
                    column: x => x.ShipmentId,
                    principalTable: "Shipments",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateIndex(
            name: "IX_ShipmentSimulationDecisionLogs_ExceptionCaseId",
            table: "ShipmentSimulationDecisionLogs",
            column: "ExceptionCaseId");

        migrationBuilder.CreateIndex(
            name: "IX_ShipmentSimulationDecisionLogs_RunId_TurnNumber_ShipmentId",
            table: "ShipmentSimulationDecisionLogs",
            columns: new[] { "RunId", "TurnNumber", "ShipmentId" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_ShipmentSimulationDecisionLogs_ShipmentId",
            table: "ShipmentSimulationDecisionLogs",
            column: "ShipmentId");

        migrationBuilder.CreateIndex(
            name: "IX_ShipmentSimulationDecisionLogs_TurnId",
            table: "ShipmentSimulationDecisionLogs",
            column: "TurnId");

        migrationBuilder.CreateIndex(
            name: "IX_ShipmentSimulationRuns_Status",
            table: "ShipmentSimulationRuns",
            column: "Status");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "ShipmentSimulationDecisionLogs");

        migrationBuilder.DropTable(
            name: "ShipmentSimulationRuns");
    }
}
