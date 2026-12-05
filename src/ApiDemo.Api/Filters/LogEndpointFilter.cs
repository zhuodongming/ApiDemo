using Microsoft.AspNetCore.Diagnostics;
using System.Text;

namespace ApiDemo.Api.Filters
{
    /// <summary>
    /// 日志过滤器
    /// </summary>
    ///
    public class LogEndpointFilter(ILogger<LogEndpointFilter> logger) : IEndpointFilter
    {
        private readonly ILogger<LogEndpointFilter> _logger = logger;

        /// <summary>
        /// 
        /// </summary>
        public async ValueTask<object?> InvokeAsync(EndpointFilterInvocationContext context, EndpointFilterDelegate next)
        {
            var body = new byte[context.HttpContext.Request.ContentLength ?? 0];
            var ms = new MemoryStream(body)
            {
                Position = 0
            };

            await context.HttpContext.Request.BodyReader.CopyToAsync(ms);//未生效

            var bodyString = Encoding.UTF8.GetString(body);

            _logger.LogInformation("admin api log test1:" + bodyString);

            var result = await next(context);

            _logger.LogInformation("admin api log test2:" + bodyString);

            return result;
        }
    }
}
