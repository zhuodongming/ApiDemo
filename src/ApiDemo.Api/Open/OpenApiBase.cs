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
        public static void RegisterApis(RouteGroupBuilder routeGroupBuilder)
        {
            var routeGroup = routeGroupBuilder.MapGroup("api/open")//路由前缀
                .WithGroupName("OpenApi")//swagger分组
                .RequireAuthorization("OpenApi");//使用的认证授权策略

            ResourceOpenApi.RegisterApis(routeGroup);
        }
    }
}
