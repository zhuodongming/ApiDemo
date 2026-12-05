using ApiDemo.Api.Admin.Account;
using ApiDemo.Api.Admin.Common;
using ApiDemo.Api.ExceptionHandlers;
using ApiDemo.Api.Filters;
using System.Text;

namespace ApiDemo.Api.Admin
{
    /// <summary>
    /// 管理Api基类
    /// </summary>
    public class AdminApiBase
    {
        /// <summary>
        /// 注册管理Api
        /// </summary>
        public static void RegisterApis(RouteGroupBuilder routeGroupBuilder)
        {
            var routeGroup = routeGroupBuilder.MapGroup("api/admin")//路由前缀
                .WithGroupName("AdminApi")//swagger分组
                .RequireAuthorization("AdminApi");//使用的认证授权策略                

            AccountAdminApi.RegisterApis(routeGroup);
            ResourceAdminApi.RegisterApis(routeGroup);

            routeGroup.MapGet("/OtherExceptionTest", () =>
            {
                throw new InvalidOperationException("Sample Exception");
            }).AllowAnonymous();

            routeGroup.MapGet("/BusinessExceptionTest", () =>
            {
                throw new BusinessException("BusinessException Test");
            }).AllowAnonymous();
        }
    }
}
