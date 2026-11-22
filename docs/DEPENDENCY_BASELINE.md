# ParcelFlow — Dependency Baseline Snapshot

Checked: **20 November 2026**. This is a reference snapshot for the initial project setup, not a reason to skip version verification. Before adding/updating a package, re-check the latest stable version and its compatibility with the target framework. Keep all versions in `Directory.Packages.props`.

| Component | Verified baseline | Notes |
|---|---:|---|
| .NET SDK | `11.0.100` | Stable .NET 11 SDK.
| C# language | `15` | Default language version for `net11.0`; native union types are stable and do not require `LangVersion=preview`. |
| .NET MAUI | `11.0.10` | Current MAUI 11 patch shown in Microsoft's support policy snapshot. Use the matching workload/template. |
| EF Core SQL Server provider | `11.0.0` | `Microsoft.EntityFrameworkCore.SqlServer`; targets `net11.0`. |
| Aspire SQL Server hosting | `17.0.0` | `Aspire.Hosting.SqlServer`; verify its companion AppHost SDK/package versions via current Aspire template. |
| Azure Monitor OpenTelemetry ASP.NET Core | `1.6.0` | `Azure.Monitor.OpenTelemetry.AspNetCore`; optional exporter only. Verify current stable release before use. |

## Notes

- The SQL Server EF provider supports Microsoft SQL Server and Azure SQL. The official provider documentation should be consulted for the currently supported server versions and provider-specific options.
- The official Aspire SQL Server hosting integration can model one SQL Server resource/database, inject connection properties into the API, and persist SQL Server data through a named data volume. For database containers, use both `WithDataVolume()` and `WithPersistentLifetime()` when supported by the selected Aspire version.
- C# 15 union declaration syntax is `public union Result<TValue, TError>(TValue, TError);`. `Result<PackageDto, Error>` is the concrete application type. Do not enable preview language mode for this feature.
- Do not copy this snapshot blindly into projects created later. New stable patches may exist. Phase 0 is required to re-check package compatibility and record the exact selected versions.

## Official sources

- .NET downloads: https://dotnet.microsoft.com/en-us/download/dotnet/11.0
- .NET support policy: https://dotnet.microsoft.com/en-us/platform/support/policy
- .NET MAUI support policy: https://dotnet.microsoft.com/en-us/platform/support/policy/maui
- C# 15: https://learn.microsoft.com/dotnet/csharp/whats-new/csharp-15
- EF Core SQL Server provider: https://learn.microsoft.com/ef/core/providers/sql-server/
- EF Core SQL Server package: https://www.nuget.org/packages/Microsoft.EntityFrameworkCore.SqlServer
- Aspire SQL Server package: https://www.nuget.org/packages/Aspire.Hosting.SqlServer
- Aspire SQL Server integration: https://learn.microsoft.com/dotnet/aspire/database/sql-server-integrations
- Azure Monitor OpenTelemetry package: https://www.nuget.org/packages/Azure.Monitor.OpenTelemetry.AspNetCore
