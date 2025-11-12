using CandidateApi.Core.Domain;
using CandidateApi.Core.Repositories;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using System.Net;
using System.Text.Json;

namespace CandidateApi.Core.Middleware;

public class ErrorHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ErrorHandlingMiddleware> _logger;

    public ErrorHandlingMiddleware(RequestDelegate next, ILogger<ErrorHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task Invoke(HttpContext ctx)
    {
        try
        {
            await _next(ctx);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unhandled exception");

            // Attempt to save log entry to DB (resolve repo from request scope)
            try
            {
                var repo = ctx.RequestServices.GetRequiredService<ILogRepository>();
                var entry = new LogEntry { Message = ex.Message, StackTrace = ex.StackTrace };
                await repo.AddAsync(entry);
            }
            catch (Exception inner)
            {
                _logger.LogError(inner, "Failed to store log entry in DB");
            }

            ctx.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
            ctx.Response.ContentType = "application/json";
            var payload = JsonSerializer.Serialize(new { error = "An internal error occurred." });
            await ctx.Response.WriteAsync(payload);
        }
    }
}