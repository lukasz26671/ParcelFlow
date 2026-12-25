using System.Security.Claims;
using System.Text.Json.Serialization;
using System.Threading.RateLimiting;
using Asp.Versioning;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Extensions.Options;
using ParcelFlow.Api.ErrorHandling;
using ParcelFlow.Domain.Common;
using ParcelFlow.Domain.Serialization;
using ParcelFlow.Domain.Entities.Orders;

namespace ParcelFlow.Api.Configuration;

public static class ApiServiceCollectionExtensions
{
    public static IServiceCollection AddParcelFlowApiPlatform(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services
            .AddOptions<CorsOptions>()
            .Bind(configuration.GetSection(CorsOptions.SectionName))
            .ValidateDataAnnotations()
            .ValidateOnStart();

        services
            .AddOptions<RateLimitingOptions>()
            .Bind(configuration.GetSection(RateLimitingOptions.SectionName))
            .ValidateDataAnnotations()
            .ValidateOnStart();

        services.AddCors(options =>
        {
            options.AddPolicy(CorsOptions.PolicyName, policy =>
            {
                var cors = configuration.GetSection(CorsOptions.SectionName).Get<CorsOptions>()
                    ?? new CorsOptions();
                policy.WithOrigins(cors.AllowedOrigins)
                    .AllowAnyHeader()
                    .AllowAnyMethod()
                    .AllowCredentials();
            });
        });

        services
            .AddApiVersioning(options =>
            {
                options.DefaultApiVersion = new ApiVersion(
                    ApiRouteConstants.MajorVersion,
                    ApiRouteConstants.MinorVersion);
                options.AssumeDefaultVersionWhenUnspecified = false;
                options.ReportApiVersions = true;
                options.ApiVersionReader = new UrlSegmentApiVersionReader();
            })
            .AddApiExplorer(options =>
            {
                options.GroupNameFormat = "'v'VVV";
                options.SubstituteApiVersionInUrl = true;
            });

        services.ConfigureHttpJsonOptions(options =>
        {
            options.SerializerOptions.Converters.Add(new StronglyTypedIdJsonConverterFactory());
            options.SerializerOptions.Converters.Add(new JsonStringEnumConverter<OrderPriority>());
            options.SerializerOptions.Converters.Add(new JsonStringEnumConverter<DiscountType>());
            options.SerializerOptions.Converters.Add(new JsonStringEnumConverter<SaleType>());
            options.SerializerOptions.Converters.Add(new VatJsonConverter());
        });

        services.AddOpenApi(ApiRouteConstants.OpenApiDocumentName, options =>
        {
            options.AddDocumentTransformer((document, _, _) =>
            {
                document.Info.Title = ApiRouteConstants.OpenApiTitle;
                document.Info.Version = $"v{ApiRouteConstants.MajorVersion}";
                return Task.CompletedTask;
            });
        });

        services.AddRateLimiter(options =>
        {
            options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
            options.OnRejected = static async (context, _) =>
            {
                var httpContext = context.HttpContext;
                if (context.Lease.TryGetMetadata(MetadataName.RetryAfter, out var retryAfter))
                {
                    httpContext.Response.Headers.RetryAfter = ((int)Math.Ceiling(retryAfter.TotalSeconds)).ToString();
                }

                const string detail = "Przekroczono limit żądań. Spróbuj ponownie później.";
                var problem = ProblemDetailsMapper.CreateProblem(
                    httpContext,
                    StatusCodes.Status429TooManyRequests,
                    "Zbyt wiele żądań",
                    detail,
                    "rate-limit-exceeded",
                    ErrorCodes.HttpTooManyRequests);

                await Results.Problem(problem).ExecuteAsync(httpContext);
            };

            options.AddPolicy(RateLimitPolicyNames.Api, httpContext =>
            {
                var opts = httpContext.RequestServices
                    .GetRequiredService<IOptions<RateLimitingOptions>>()
                    .Value;

                return RateLimitPartition.GetFixedWindowLimiter(
                    ResolvePartitionKey(httpContext),
                    _ => new FixedWindowRateLimiterOptions
                    {
                        PermitLimit = opts.ApiPermitLimit,
                        Window = TimeSpan.FromSeconds(opts.ApiWindowSeconds),
                        QueueLimit = opts.QueueLimit,
                        QueueProcessingOrder = QueueProcessingOrder.OldestFirst,
                        AutoReplenishment = true,
                    });
            });

            options.AddPolicy(RateLimitPolicyNames.Mutations, httpContext =>
            {
                var opts = httpContext.RequestServices
                    .GetRequiredService<IOptions<RateLimitingOptions>>()
                    .Value;

                return RateLimitPartition.GetFixedWindowLimiter(
                    ResolvePartitionKey(httpContext),
                    _ => new FixedWindowRateLimiterOptions
                    {
                        PermitLimit = opts.MutationPermitLimit,
                        Window = TimeSpan.FromSeconds(opts.MutationWindowSeconds),
                        QueueLimit = opts.QueueLimit,
                        QueueProcessingOrder = QueueProcessingOrder.OldestFirst,
                        AutoReplenishment = true,
                    });
            });
        });

        return services;
    }

    private static string ResolvePartitionKey(HttpContext httpContext)
    {
        if (httpContext.User.Identity?.IsAuthenticated == true)
        {
            var userId = httpContext.User.FindFirstValue(ClaimTypes.NameIdentifier)
                ?? httpContext.User.FindFirstValue("sub")
                ?? httpContext.User.Identity.Name;

            if (!string.IsNullOrWhiteSpace(userId))
            {
                return $"user:{userId}";
            }
        }

        var ip = httpContext.Connection.RemoteIpAddress?.ToString();
        return string.IsNullOrWhiteSpace(ip) ? "anon" : $"ip:{ip}";
    }
}
