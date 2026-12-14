using System.Globalization;
using System.Collections;
using System.Reflection;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.Extensions.Logging;
using ParcelFlow.Infrastructure.Persistence;

namespace ParcelFlow.Maui;

/// <summary>
/// Lab-only EF Core browser. It uses the same ParcelFlowDbContext and SQL schema
/// as the API, while keeping the native UI independent from the web frontend.
/// </summary>
public sealed class LabDataService(
    IDbContextFactory<ParcelFlowDbContext> contextFactory,
    ILoggerFactory loggerFactory)
{
    private static readonly MethodInfo SetMethod = typeof(DbContext)
        .GetMethods(BindingFlags.Instance | BindingFlags.Public)
        .Single(method =>
            method.Name == nameof(DbContext.Set) &&
            method.IsGenericMethodDefinition &&
            method.GetParameters().Length == 0);

    public async Task InitializeAsync(CancellationToken cancellationToken = default)
    {
        await using var db = await contextFactory.CreateDbContextAsync(cancellationToken);
        await db.Database.MigrateAsync(cancellationToken);

        var referenceSeeder = new ReferenceDataSeeder(db, loggerFactory.CreateLogger<ReferenceDataSeeder>());
        await referenceSeeder.SeedAsync(cancellationToken);
        var demoSeeder = new DemoDataSeeder(db, loggerFactory.CreateLogger<DemoDataSeeder>());
        await demoSeeder.SeedAsync(cancellationToken);
    }

    public async Task<bool> CanConnectAsync(CancellationToken cancellationToken = default)
    {
        await using var db = await contextFactory.CreateDbContextAsync(cancellationToken);
        return await db.Database.CanConnectAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<LabTableDefinition>> GetTablesAsync(
        CancellationToken cancellationToken = default)
    {
        await using var db = await contextFactory.CreateDbContextAsync(cancellationToken);

        return db.Model.GetEntityTypes()
            .Where(type =>
                !type.ClrType.IsAbstract &&
                !type.IsOwned() &&
                type.GetTableName() is not null)
            .OrderBy(type => type.ClrType.Name, StringComparer.Ordinal)
            .Select(type => CreateDefinition(type))
            .ToArray();
    }

    public async Task<LabTableData> ReadTableAsync(
        string entityName,
        CancellationToken cancellationToken = default)
    {
        await using var db = await contextFactory.CreateDbContextAsync(cancellationToken);
        var entityType = ResolveEntityType(db, entityName);
        var definition = CreateDefinition(entityType);
        var scalarProperties = entityType.GetProperties()
            .Where(property => !property.IsShadowProperty() && property.PropertyInfo is not null)
            .ToArray();
        var referenceNavigations = entityType.GetNavigations()
            .Where(navigation => !navigation.IsCollection)
            .ToArray();

        var columns = scalarProperties
            .Select(property => new LabColumn(property.Name, property.Name))
            .Concat(referenceNavigations.Select(navigation =>
                new LabColumn(navigation.Name, $"{navigation.Name} (powiązanie)")))
            .ToArray();

        var query = (IQueryable)SetMethod.MakeGenericMethod(entityType.ClrType).Invoke(db, null)!;
        var rows = new List<LabRow>();

        // Buffer before navigation loads to avoid opening another SQL reader while
        // the first query is still being enumerated.
        var entities = ((IEnumerable)query).Cast<object>().Take(200).ToList();
        foreach (var entity in entities)
        {
            cancellationToken.ThrowIfCancellationRequested();

            if (entity is null)
            {
                continue;
            }

            var cells = scalarProperties
                .Select(property => new LabCell(FormatValue(property.PropertyInfo!.GetValue(entity))))
                .ToList();

            foreach (var navigation in referenceNavigations)
            {
                // Load the principal object so the table shows a readable relation
                // (for example Customer.Name), not only the raw CustomerId.
                await db.Entry(entity).Reference(navigation.Name).LoadAsync(cancellationToken);
                var related = entity.GetType().GetProperty(navigation.Name)?.GetValue(entity);
                cells.Add(new LabCell(FormatRelatedValue(related)));
            }

            rows.Add(new LabRow(cells));
            if (rows.Count >= 200)
            {
                break;
            }
        }

        return new LabTableData(definition, columns, rows);
    }

    public async Task<IReadOnlyList<LabCreateField>> GetCreateFieldsAsync(
        string entityName,
        CancellationToken cancellationToken = default)
    {
        await using var db = await contextFactory.CreateDbContextAsync(cancellationToken);
        var entityType = ResolveEntityType(db, entityName);
        EnsureCreatable(entityType);

        var factory = FindFactory(entityType.ClrType)!;
        return factory.GetParameters()
            .Where(parameter =>
                !(parameter.Name == "id" && parameter.IsOptional) &&
                parameter.Name != "createdAtUtc")
            .Select(parameter =>
            {
                var fieldType = Nullable.GetUnderlyingType(parameter.ParameterType) ?? parameter.ParameterType;
                var choices = fieldType.IsEnum
                    ? Enum.GetNames(fieldType)
                    : fieldType == typeof(bool)
                        ? new[] { "true", "false" }
                        : Array.Empty<string>();

                var defaultValue = parameter.HasDefaultValue && parameter.DefaultValue is not null
                    ? Convert.ToString(parameter.DefaultValue, CultureInfo.InvariantCulture)
                    : null;

                return new LabCreateField(
                    parameter.Name ?? "field",
                    parameter.Name ?? "Pole",
                    fieldType.Name,
                    IsRequired(parameter),
                    defaultValue,
                    choices);
            })
            .ToArray();
    }

    public async Task CreateAsync(
        string entityName,
        IReadOnlyDictionary<string, string?> values,
        CancellationToken cancellationToken = default)
    {
        await using var db = await contextFactory.CreateDbContextAsync(cancellationToken);
        var entityType = ResolveEntityType(db, entityName);
        EnsureCreatable(entityType);

        var factory = FindFactory(entityType.ClrType)!;
        var arguments = factory.GetParameters()
            .Select(parameter => BuildArgument(parameter, values))
            .ToArray();

        var entity = factory.Invoke(null, arguments)
            ?? throw new InvalidOperationException($"Fabryka {entityType.ClrType.Name}.Create zwróciła null.");

        db.Add(entity);
        await db.SaveChangesAsync(cancellationToken);
    }

    private static IEntityType ResolveEntityType(DbContext db, string entityName) =>
        db.Model.GetEntityTypes().SingleOrDefault(type =>
            string.Equals(type.ClrType.Name, entityName, StringComparison.OrdinalIgnoreCase) &&
            !type.ClrType.IsAbstract &&
            !type.IsOwned() &&
            type.GetTableName() is not null)
        ?? throw new InvalidOperationException($"Nie znaleziono tabeli '{entityName}' w modelu EF Core.");

    private static LabTableDefinition CreateDefinition(IEntityType entityType)
    {
        var hasForeignKeys = entityType.GetForeignKeys().Any();
        var canCreate = !hasForeignKeys && FindFactory(entityType.ClrType) is not null;

        return new LabTableDefinition(
            entityType.ClrType.Name,
            GetPolishName(entityType.ClrType.Name),
            hasForeignKeys,
            canCreate);
    }

    private static void EnsureCreatable(IEntityType entityType)
    {
        if (entityType.GetForeignKeys().Any())
        {
            throw new InvalidOperationException(
                "Dodawanie w tym widoku jest dostępne wyłącznie dla tabel bez kluczy obcych.");
        }

        if (FindFactory(entityType.ClrType) is null)
        {
            throw new InvalidOperationException(
                $"Encja {entityType.ClrType.Name} nie udostępnia publicznej metody Create.");
        }
    }

    private static MethodInfo? FindFactory(Type entityType) =>
        entityType.GetMethods(BindingFlags.Public | BindingFlags.Static)
            .Where(method =>
                method.Name == "Create" &&
                method.ReturnType == entityType)
            .OrderByDescending(method => method.GetParameters().Length)
            .FirstOrDefault();

    private static object? BuildArgument(
        ParameterInfo parameter,
        IReadOnlyDictionary<string, string?> values)
    {
        var name = parameter.Name ?? string.Empty;

        if (name.Equals("createdAtUtc", StringComparison.OrdinalIgnoreCase) &&
            parameter.ParameterType == typeof(DateTimeOffset))
        {
            return DateTimeOffset.UtcNow;
        }

        if (!values.TryGetValue(name, out var raw) || string.IsNullOrWhiteSpace(raw))
        {
            if (parameter.IsOptional)
            {
                return parameter.DefaultValue is DBNull ? Type.Missing : parameter.DefaultValue;
            }

            if (IsNullable(parameter))
            {
                return null;
            }

            throw new InvalidOperationException($"Pole '{name}' jest wymagane.");
        }

        var targetType = Nullable.GetUnderlyingType(parameter.ParameterType) ?? parameter.ParameterType;
        return ConvertString(raw, targetType);
    }

    private static bool IsRequired(ParameterInfo parameter) => !parameter.IsOptional && !IsNullable(parameter);

    private static bool IsNullable(ParameterInfo parameter)
    {
        if (Nullable.GetUnderlyingType(parameter.ParameterType) is not null)
        {
            return true;
        }

        return !parameter.ParameterType.IsValueType &&
               new NullabilityInfoContext().Create(parameter).ReadState == NullabilityState.Nullable;
    }

    private static object ConvertString(string raw, Type targetType)
    {
        if (targetType == typeof(string))
        {
            return raw.Trim();
        }

        if (targetType == typeof(bool))
        {
            return bool.Parse(raw);
        }

        if (targetType.IsEnum)
        {
            return Enum.Parse(targetType, raw, ignoreCase: true);
        }

        if (targetType == typeof(DateOnly))
        {
            return DateOnly.Parse(raw, CultureInfo.InvariantCulture);
        }

        if (targetType == typeof(DateTimeOffset))
        {
            return DateTimeOffset.Parse(raw, CultureInfo.InvariantCulture);
        }

        if (targetType == typeof(decimal))
        {
            return decimal.Parse(raw, NumberStyles.Number, CultureInfo.InvariantCulture);
        }

        if (targetType == typeof(double))
        {
            return double.Parse(raw, NumberStyles.Number, CultureInfo.InvariantCulture);
        }

        if (targetType == typeof(float))
        {
            return float.Parse(raw, NumberStyles.Number, CultureInfo.InvariantCulture);
        }

        if (targetType == typeof(int))
        {
            return int.Parse(raw, NumberStyles.Integer, CultureInfo.InvariantCulture);
        }

        if (targetType == typeof(long))
        {
            return long.Parse(raw, NumberStyles.Integer, CultureInfo.InvariantCulture);
        }

        if (targetType == typeof(Guid))
        {
            return Guid.Parse(raw);
        }

        // Strongly typed IDs in ParcelFlow expose From(int/long/Guid).
        var fromFactory = targetType.GetMethods(BindingFlags.Public | BindingFlags.Static)
            .FirstOrDefault(method =>
                method.Name == "From" &&
                method.ReturnType == targetType &&
                method.GetParameters().Length == 1);

        if (fromFactory is not null)
        {
            var primitiveType = fromFactory.GetParameters()[0].ParameterType;
            var primitive = ConvertString(raw, primitiveType);
            return fromFactory.Invoke(null, new[] { primitive })!;
        }

        throw new NotSupportedException($"Typ pola '{targetType.Name}' nie jest obsługiwany w formularzu.");
    }

    private static string FormatValue(object? value)
    {
        if (value is null)
        {
            return "—";
        }

        return value switch
        {
            DateTimeOffset dateTimeOffset => dateTimeOffset.ToLocalTime().ToString("yyyy-MM-dd HH:mm", CultureInfo.CurrentCulture),
            DateOnly dateOnly => dateOnly.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
            DateTime dateTime => dateTime.ToLocalTime().ToString("yyyy-MM-dd HH:mm", CultureInfo.CurrentCulture),
            byte[] bytes => Convert.ToHexString(bytes),
            bool boolean => boolean ? "Tak" : "Nie",
            IFormattable formattable => formattable.ToString(null, CultureInfo.CurrentCulture) ?? "—",
            _ => value.ToString() ?? "—",
        };
    }

    private static string FormatRelatedValue(object? related)
    {
        if (related is null)
        {
            return "—";
        }

        var type = related.GetType();
        var firstName = type.GetProperty("FirstName")?.GetValue(related)?.ToString();
        var lastName = type.GetProperty("LastName")?.GetValue(related)?.ToString();
        if (!string.IsNullOrWhiteSpace(firstName) || !string.IsNullOrWhiteSpace(lastName))
        {
            return $"{firstName} {lastName}".Trim();
        }

        foreach (var candidate in new[] { "Name", "OrderNumber", "PackageNumber", "TrackingNumber", "Code", "EmployeeNumber" })
        {
            var text = type.GetProperty(candidate)?.GetValue(related)?.ToString();
            if (!string.IsNullOrWhiteSpace(text))
            {
                return text;
            }
        }

        return related.ToString() ?? "—";
    }

    private static string GetPolishName(string entityName) => entityName switch
    {
        "Customer" => "Klienci",
        "Employee" => "Pracownicy",
        "ProductCategory" => "Kategorie produktów",
        "Carrier" => "Przewoźnicy",
        "PackageType" => "Typy paczek",
        "ConveyorLine" => "Linie sortujące",
        "Product" => "Produkty",
        "Order" => "Zamówienia",
        "OrderItem" => "Pozycje zamówień",
        "PackingStation" => "Stanowiska pakowania",
        "Package" => "Paczki",
        "PackageItem" => "Zawartość paczek",
        "SortingZone" => "Strefy sortowania",
        "Shipment" => "Przesyłki",
        "ShipmentEvent" => "Zdarzenia przesyłek",
        "ShipmentSimulationRun" => "Symulacje przesyłek",
        "ShipmentSimulationDecisionLog" => "Decyzje symulacji",
        "ExceptionCase" => "Obsługa wyjątków",
        "ExceptionReasonCode" => "Powody wyjątków",
        "AuditEntry" => "Dziennik audytowy",
        "DictionaryItem" => "Elementy słowników",
        "DocumentNumberSeries" => "Serie numeracji",
        _ => entityName,
    };
}

public sealed record LabTableDefinition(
    string Name,
    string DisplayName,
    bool HasForeignKeys,
    bool CanCreate);

public sealed record LabColumn(string Name, string Header);
public sealed record LabCell(string Value);
public sealed record LabRow(IReadOnlyList<LabCell> Cells);
public sealed record LabCreateField(
    string Name,
    string Label,
    string TypeName,
    bool Required,
    string? DefaultValue,
    IReadOnlyList<string> Choices);

public sealed record LabTableData(
    LabTableDefinition Definition,
    IReadOnlyList<LabColumn> Columns,
    IReadOnlyList<LabRow> Rows);