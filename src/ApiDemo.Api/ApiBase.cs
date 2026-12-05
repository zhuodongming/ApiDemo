using ApiDemo.Api.Admin;
using ApiDemo.Api.ExceptionHandlers;
using ApiDemo.Api.Filters;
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
            var routeGroup = app.MapGroup("");
            //routeGroup.AddEndpointFilter<LogEndpointFilter>();//添加日志过滤器

            AdminApiBase.RegisterApis(routeGroup);
            OpenApiBase.RegisterApis(routeGroup);
        }
    }
}
