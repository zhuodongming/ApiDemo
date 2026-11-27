using ApiDemo.Api.Open.Common;

namespace ApiDemo.Api.Open
{
    /// <summary>
    /// 开放Api基类
    /// </summary>
    public class OpenApiBase
    {
        /// <summary>
        /// 注册开放Api
        /// </summary>
        public static void RegisterApis(WebApplication app)
        {
            var routeGroup = app.MapGroup("api/open").WithGroupName("OpenApi");

            ResourceOpenApi.RegisterApis(routeGroup);
        }
    }
}
