using RequestLoggingDemo.Api.Services.Interfaces;
using System.Diagnostics;

namespace RequestLoggingDemo.Api.Middleware
{
    public sealed class RequestLoggingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogWriterService _logWriter;

        public RequestLoggingMiddleware(
            RequestDelegate next,
            ILogWriterService logWriter)
        {
            _next = next;
            _logWriter = logWriter;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            Stopwatch stopwatch = Stopwatch.StartNew();

            try
            {
                await _next(context);
            }
            finally
            {
                stopwatch.Stop();

                string method =
                    context.Request.Method;

                string url =
                    $"{context.Request.Scheme}://" +
                    $"{context.Request.Host}" +
                    $"{context.Request.Path}" +
                    $"{context.Request.QueryString}";

                int statusCode =
                    context.Response.StatusCode;

                double elapsedMilliseconds =
                    stopwatch.Elapsed.TotalMilliseconds;

                string logMessage =
    $"""
============================================================
Timestamp      : {DateTime.UtcNow:yyyy-MM-dd HH:mm:ss} UTC

HTTP Method    : {method}

URL            : {url}

Status Code    : {statusCode}

Response Time  : {elapsedMilliseconds:F2} ms
============================================================

""";

                await _logWriter.WriteLogAsync(
                    logMessage);
            }
        }
    }
}
