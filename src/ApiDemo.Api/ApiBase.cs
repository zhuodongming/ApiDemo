using ApiDemo.Api.Admin;
using ApiDemo.Api.Open;

namespace ApiDemo.Api
{
    /// <summary>
    /// Api基类
    /// </summary>
    public static class ApiBase
    {
        /// <summary>
        /// 注册Api
        /// </summary>
        public static void RegisterApis(this WebApplication app)
        {
            AdminApiBase.RegisterApis(app);
            OpenApiBase.RegisterApis(app);
        }
    }
}
