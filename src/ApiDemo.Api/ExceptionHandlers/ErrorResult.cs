namespace ApiDemo.Api.ExceptionHandlers
{
    /// <summary>
    /// 错误Result
    /// </summary>
    public class ErrorResult
    {
        /// <summary>
        /// 错误码
        /// </summary>
        public int ErrorCode { get; set; }

        /// <summary>
        /// 错误信息
        /// </summary>
        public string? ErrorMessage { get; set; }
    }
}
