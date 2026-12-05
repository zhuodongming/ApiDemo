using System.Diagnostics;
using System.Reflection.PortableExecutable;
using System.Text;

namespace ApiDemo.Api.Middlewares
{
    /// <summary>
    /// 日志中间件
    /// </summary>
    ///
    public class LogMiddleware(RequestDelegate next, ILogger<LogMiddleware> logger)
    {
        private readonly RequestDelegate _next = next;
        private readonly ILogger<LogMiddleware> _logger = logger;

        ///
        public async Task InvokeAsync(HttpContext context)
        {
            var request = context.Request;
            var response = context.Response;

            var requestBody = string.Empty;
            var responseBody = string.Empty;

            // 请求体读取
            if (request.ContentLength > 0
                && request.Body.CanRead
                && !IsMultipart(request.ContentType))
            {
                request.EnableBuffering();
                using var sr = new StreamReader(request.Body, Encoding.UTF8, leaveOpen: true);
                requestBody = await sr.ReadToEndAsync();
                request.Body.Position = 0;
            }

            var originalResponseBody = response.Body;
            using var responseMs = new MemoryStream();
            response.Body = responseMs;

            try
            {
                await _next(context);

                if (response.HasStarted)
                {
                    _logger.LogWarning("Response already started, cannot capture body {Path}", request.Path);
                    return;
                }

                if (response.ContentType != null
                    && response.ContentType.Contains("application/json", StringComparison.OrdinalIgnoreCase))
                {
                    responseMs.Position = 0;
                    using var reader = new StreamReader(responseMs, Encoding.UTF8, leaveOpen: true);
                    responseBody = await reader.ReadToEndAsync();
                }

                responseMs.Position = 0;
                await responseMs.CopyToAsync(originalResponseBody);

                _logger.LogInformation(
                    "HttpTrace | {Method} {Path} | Status:{StatusCode} | ReqBody:{ReqBody} | RespBody:{RespBody}",
                    request.Method,
                    request.Path,
                    response.StatusCode,
                    requestBody,
                    responseBody);
            }
            finally
            {
                response.Body = originalResponseBody;
            }
        }

        private static bool IsMultipart(string? contentType)
        {
            return contentType != null
                   && contentType.Contains("multipart/form-data", StringComparison.OrdinalIgnoreCase);
        }
    }
}
