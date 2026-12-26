using System.Diagnostics;
using System.Text;

namespace ApiDemo.Api.Middlewares
{
    /// <summary>
    /// 请求/响应报文日志中间件（基于 ILogger，输出到 Serilog）
    /// </summary>
    public class LogMiddleware(RequestDelegate next, ILogger<LogMiddleware> logger)
    {
        /// <summary>
        /// 敏感字段名，记录报文时脱敏
        /// </summary>
        private static readonly string[] SensitiveKeys = ["password", "pwd", "secret", "token", "authorization", "cookie"];

        private readonly RequestDelegate _next = next;
        private readonly ILogger<LogMiddleware> _logger = logger;

        /// <summary>
        /// 执行中间件
        /// </summary>
        public async Task InvokeAsync(HttpContext context)
        {
            var request = context.Request;
            var response = context.Response;
            var sw = Stopwatch.StartNew();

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
            }
            catch (Exception ex)
            {
                // 异常本身由全局异常处理器记录，这里只记录本次请求的报文，便于排查
                _logger.LogError(ex, "HttpTrace | {TraceId} | {Method} {Path} | 未处理异常，耗时 {ElapsedMs}ms | ReqBody:{ReqBody}",
                    context.TraceIdentifier, request.Method, request.Path, sw.ElapsedMilliseconds, Mask(requestBody));
                throw;
            }
            finally
            {
                response.Body = originalResponseBody;
            }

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

            var level = response.StatusCode >= 500 ? LogLevel.Error
                : response.StatusCode >= 400 ? LogLevel.Warning
                : LogLevel.Information;

            _logger.Log(level,
                "HttpTrace | {TraceId} | {Method} {Path} | Status:{StatusCode} | 耗时:{ElapsedMs}ms | ReqBody:{ReqBody} | RespBody:{RespBody}",
                context.TraceIdentifier,
                request.Method,
                request.Path,
                response.StatusCode,
                sw.ElapsedMilliseconds,
                Mask(requestBody),
                Mask(responseBody));
        }

        private static bool IsMultipart(string? contentType)
        {
            return contentType != null
                   && contentType.Contains("multipart/form-data", StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>
        /// 对 JSON 报文中的敏感字段脱敏（Password、access_token 等），非 JSON 原样返回
        /// </summary>
        private static string Mask(string body)
        {
            if (string.IsNullOrWhiteSpace(body) || (body.TrimStart()[0] is not ('{' or '[')))
                return body;

            try
            {
                using var doc = System.Text.Json.JsonDocument.Parse(body);
                using var ms = new MemoryStream();
                using (var writer = new System.Text.Json.Utf8JsonWriter(ms))
                {
                    WriteMasked(doc.RootElement, writer);
                }
                return Encoding.UTF8.GetString(ms.ToArray());
            }
            catch (System.Text.Json.JsonException)
            {
                return body;
            }
        }

        private static void WriteMasked(System.Text.Json.JsonElement element, System.Text.Json.Utf8JsonWriter writer)
        {
            switch (element.ValueKind)
            {
                case System.Text.Json.JsonValueKind.Object:
                    writer.WriteStartObject();
                    foreach (var prop in element.EnumerateObject())
                    {
                        writer.WritePropertyName(prop.Name);
                        if (SensitiveKeys.Any(k => prop.Name.Contains(k, StringComparison.OrdinalIgnoreCase)))
                            writer.WriteStringValue("***");
                        else
                            WriteMasked(prop.Value, writer);
                    }
                    writer.WriteEndObject();
                    break;
                case System.Text.Json.JsonValueKind.Array:
                    writer.WriteStartArray();
                    foreach (var item in element.EnumerateArray())
                        WriteMasked(item, writer);
                    writer.WriteEndArray();
                    break;
                default:
                    element.WriteTo(writer);
                    break;
            }
        }
    }
}
