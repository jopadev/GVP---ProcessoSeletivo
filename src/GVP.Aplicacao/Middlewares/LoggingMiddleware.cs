using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using System.Diagnostics;

namespace GVP.Aplicacao.Middlewares
{
    public class LoggingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<LoggingMiddleware> _logger;

        public LoggingMiddleware(RequestDelegate next, ILogger<LoggingMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            var correlationId = GetOrCreateCorrelationId(context);

            using (_logger.BeginScope(new Dictionary<string, object>
            {
                ["CorrelationId"] = correlationId
            }))
            {
                var stopwatch = Stopwatch.StartNew();

                try
                {
                    LogRequest(context);

                    await _next(context);

                    stopwatch.Stop();

                    LogResponse(context, stopwatch.ElapsedMilliseconds);
                }
                catch (Exception ex)
                {
                    stopwatch.Stop();

                    LogError(context, ex, stopwatch.ElapsedMilliseconds);

                    throw;
                }
            }
        }

        private string GetOrCreateCorrelationId(HttpContext context)
        {
            const string header = "X-Correlation-ID";

            if (context.Request.Headers.TryGetValue(header, out var correlationId))
            {
                context.Response.Headers[header] = correlationId;
                return correlationId!;
            }

            var newId = Guid.NewGuid().ToString();

            context.Request.Headers[header] = newId;
            context.Response.Headers[header] = newId;

            return newId;
        }

        private void LogRequest(HttpContext context)
        {
            _logger.LogInformation("➡️ Request: {method} {url} | Body: {body}",
                context.Request.Method,
                context.Request.Path,
                ReadRequestBody(context).Result);
        }

        private void LogResponse(HttpContext context, long duration)
        {
            _logger.LogInformation("Response: {statusCode} | Tempo: {duration}ms",
                context.Response.StatusCode,
                duration);
        }

        private void LogError(HttpContext context, Exception ex, long duration)
        {
            _logger.LogError(ex,
                "Erro: {method} {url} | Status: 500 | Tempo: {duration}ms",
                context.Request.Method,
                context.Request.Path,
                duration);
        }

        private async Task<string> ReadRequestBody(HttpContext context)
        {
            context.Request.EnableBuffering();

            using var reader = new StreamReader(
                context.Request.Body,
                leaveOpen: true);

            var body = await reader.ReadToEndAsync();

            context.Request.Body.Position = 0;

            return string.IsNullOrWhiteSpace(body) ? "{}" : body;
        }
    }
}
