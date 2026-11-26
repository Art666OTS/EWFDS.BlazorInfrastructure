using EWFDSBL8DAL.Diagnostics;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace EWFDS.Infrastructure.Common.Hosting;

/// <summary>
/// Maps the shared schema diagnostics for business objects. Hosts can apply an authorization
/// policy to the returned route group before serving these potentially detailed reports.
/// </summary>
public static class SchemaHealthEndpointsExtensions
{
    /// <summary>
    /// Maps endpoints for checking all business objects, tables, views, or one named object.
    /// </summary>
    public static RouteGroupBuilder MapSchemaHealthEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/health/schema");

        group.MapGet("", (IServiceProvider sp, ILoggerFactory loggerFactory) =>
            RunSchemaHealthCheck(sp, loggerFactory.CreateLogger("SchemaHealthEndpoints"), null, "all"));

        group.MapGet("/tables", (IServiceProvider sp, ILoggerFactory loggerFactory) =>
            RunSchemaHealthCheck(sp, loggerFactory.CreateLogger("SchemaHealthEndpoints"), ObjectKind.Table, "tables"));

        group.MapGet("/views", (IServiceProvider sp, ILoggerFactory loggerFactory) =>
            RunSchemaHealthCheck(sp, loggerFactory.CreateLogger("SchemaHealthEndpoints"), ObjectKind.View, "views"));

        group.MapGet("/object/{name}", (IServiceProvider sp, ILoggerFactory loggerFactory, string name) =>
            RunSchemaHealthCheck(sp, loggerFactory.CreateLogger("SchemaHealthEndpoints"), null, $"object:{name}", name));

        return group;
    }

    private static IResult RunSchemaHealthCheck(
        IServiceProvider serviceProvider,
        ILogger logger,
        ObjectKind? kind,
        string scope,
        string? businessObject = null)
    {
        var checker = new SchemaHealthChecker(serviceProvider);
        var results = checker.Run(kind, businessObject);

        if (!string.IsNullOrWhiteSpace(businessObject) && results.Count == 0)
        {
            logger.LogInformation("Schema health check ({Scope}) found no business object named '{BusinessObject}'.", scope, businessObject);
            return Results.Text($"No business object named '{businessObject}' was found.", "text/plain");
        }

        var report = SchemaHealthChecker.FormatReport(results, kind == ObjectKind.Table ? checker.RunUniqueIndexReport() : null);
        var failureCount = results.Count(r => r.HasFailure);
        if (failureCount > 0)
        {
            logger.LogWarning(
                "Schema health check ({Scope}) found {FailureCount} business object(s) with schema mismatches.{NewLine}{Report}",
                scope, failureCount, Environment.NewLine, report);
        }
        else
        {
            logger.LogInformation("Schema health check ({Scope}) passed for {Count} business object(s).", scope, results.Count);
        }

        return Results.Text(report, "text/plain");
    }
}
