using System.Data;
using System.Data.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using ParcelFlow.Application.Abstractions;
using ParcelFlow.Application.Common.Numbering;

namespace ParcelFlow.Infrastructure.Numbering;

/// <summary>
/// Allocates business numbers via an atomic SQL Server MERGE on DocumentNumberSeries.
/// Gaps are allowed (no gapless guarantee). Committed numbers are never reused.
/// Tracking numbers (15YY########) are ParcelFlow-internal shipment references, not carrier ids.
/// </summary>
public sealed class DocumentNumberGenerator(IParcelFlowDbContext db) : IDocumentNumberGenerator
{
    public async Task<string> NextOrderNumberAsync(CancellationToken cancellationToken = default)
    {
        var year = DateTime.UtcNow.Year;
        var seq = await AllocateAsync("ZAM", year, cancellationToken);
        return $"ZAM-{year}-{seq:D6}";
    }

    public async Task<string> NextPackageNumberAsync(CancellationToken cancellationToken = default)
    {
        var year = DateTime.UtcNow.Year;
        var seq = await AllocateAsync("PAC", year, cancellationToken);
        return $"PAC-{year}-{seq:D6}";
    }

    public async Task<string> NextExceptionCaseNumberAsync(CancellationToken cancellationToken = default)
    {
        var year = DateTime.UtcNow.Year;
        var seq = await AllocateAsync("WYJ", year, cancellationToken);
        return $"WYJ-{year}-{seq:D6}";
    }

    public async Task<string> NextTrackingNumberAsync(CancellationToken cancellationToken = default)
    {
        var year = DateTime.UtcNow.Year;
        var yy = year % 100;
        var seq = await AllocateAsync("TRK", year, cancellationToken);
        return $"15{yy:D2}{seq:D8}";
    }

    public async Task<string> NextCustomerCodeAsync(CancellationToken cancellationToken = default)
    {
        var seq = await AllocateAsync("CUST", 0, cancellationToken);
        return $"K{seq:D5}";
    }

    private async Task<long> AllocateAsync(string series, int periodYear, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var connection = db.Database.GetDbConnection();
        if (connection.State != ConnectionState.Open)
        {
            await db.Database.OpenConnectionAsync(cancellationToken);
        }

        await using var command = connection.CreateCommand();
        command.Transaction = db.Database.CurrentTransaction?.GetDbTransaction();
        command.CommandText = """
            MERGE DocumentNumberSeries WITH (HOLDLOCK) AS target
            USING (SELECT @series AS Series, @periodYear AS PeriodYear) AS source
            ON target.Series = source.Series AND target.PeriodYear = source.PeriodYear
            WHEN MATCHED THEN
                UPDATE SET NextValue = target.NextValue + 1
            WHEN NOT MATCHED THEN
                INSERT (Series, PeriodYear, NextValue) VALUES (source.Series, source.PeriodYear, 2)
            OUTPUT
                CASE WHEN deleted.NextValue IS NULL THEN CAST(1 AS bigint) ELSE deleted.NextValue END;
            """;

        var seriesParam = command.CreateParameter();
        seriesParam.ParameterName = "@series";
        seriesParam.Value = series;
        command.Parameters.Add(seriesParam);

        var yearParam = command.CreateParameter();
        yearParam.ParameterName = "@periodYear";
        yearParam.Value = periodYear;
        command.Parameters.Add(yearParam);

        var result = await command.ExecuteScalarAsync(cancellationToken);
        if (result is null or DBNull)
        {
            throw new InvalidOperationException($"Document number allocation failed for series '{series}'.");
        }

        return Convert.ToInt64(result);
    }
}
