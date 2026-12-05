using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using System.Text;

namespace ApiDemo.Api.ExceptionHandlers
{
    /// <summary>
    /// 全局异常处理器
    /// </summary>
    /// <remarks>
    /// 
    /// </remarks>
    public class GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger) : IExceptionHandler
    {
        private readonly ILogger<GlobalExceptionHandler> _logger = logger;

        /// <summary>
        /// 处理
        /// </summary>
        public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
        {
            _logger.LogError(exception, "Unhandled exception occurred");

            if (exception is BusinessException)
            {

            }

            var errorResult = new ErrorResult
            {
                ErrorCode = 1,
                ErrorMessage = exception.Message,
            };

            //var statusCode = exception switch
            //{
            //    ArgumentException => StatusCodes.Status400BadRequest,
            //    KeyNotFoundException => StatusCodes.Status404NotFound,
            //    InvalidOperationException => StatusCodes.Status409Conflict,
            //    _ => StatusCodes.Status500InternalServerError
            //};

            //httpContext.Response.StatusCode = StatusCodes.Status400BadRequest;

            var bytesResult = Encoding.UTF8.GetBytes(errorResult.ErrorMessage);

            await httpContext.Response.Body.WriteAsync(bytesResult, cancellationToken);

            return true;//已处理，不再继续冒泡
        }
    }
}
