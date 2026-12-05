namespace ApiDemo.Api.ExceptionHandlers
{
    /// <summary>
    /// 业务异常
    /// </summary>
    public class BusinessException(string message) : Exception(message)
    {
    }
}
